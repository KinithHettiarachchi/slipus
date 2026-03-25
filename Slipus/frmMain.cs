using Microsoft.Web.WebView2.Core;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using Slipus.Models;
using Slipus.Services;
using System.Diagnostics;

namespace Slipus
{
    public partial class frmMain : Form
    {
        private readonly SettingsService _settingsService;
        private readonly ExcelService _excelService;
        private string? _excelFilePath;
        private string? _templateFilePath;
        private Panel _statusPanel = null!;
        private Label _statusLabel = null!;
        private const int MAX_EMPLOYEES_PER_BATCH = 1000;
        private const int MAX_CONCURRENT_EXCEL_PROCESSES = 1;
        private System.Windows.Forms.Timer? _gcTimer;
        private bool _isSettingsMode = false;
        private string? _pendingPassword = null;
        private ManualResetEventSlim _passwordEvent = new ManualResetEventSlim(false);
        private string? _pendingFileType = null;
        private List<Dictionary<string, object>>? _cachedExcelData;
        private (string month, string year, string formatted)? _cachedMonthYear;

        public frmMain()
        {
            InitializeComponent();
            _settingsService = new SettingsService();
            _excelService = new ExcelService();
            SetupStatusPanel();

            // Open maximized
            this.WindowState = FormWindowState.Maximized;

            // Setup periodic garbage collection to prevent memory buildup
            _gcTimer = new System.Windows.Forms.Timer();
            _gcTimer.Interval = 60000; // Every minute
            _gcTimer.Tick += GcTimer_Tick;
            _gcTimer.Start();
        }

        private void GcTimer_Tick(object? sender, EventArgs e)
        {
            // Force garbage collection if memory usage is high
            if (GC.GetTotalMemory(false) > 100 * 1024 * 1024) // > 100 MB
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _gcTimer?.Stop();
                _gcTimer?.Dispose();
                _statusPanel?.Dispose();
                _statusLabel?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void SetupStatusPanel()
        {
            // Create status panel
            _statusPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 50,
                BackColor = Color.FromArgb(45, 45, 48),
                Padding = new Padding(20, 10, 20, 10),
                Visible = false
            };

            _statusLabel = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoSize = false
            };

            _statusPanel.Controls.Add(_statusLabel);
            this.Controls.Add(_statusPanel);
            _statusPanel.BringToFront();
        }

        private void ShowStatus(string message, Color backgroundColor)
        {
            _statusLabel.Text = message;
            _statusPanel.BackColor = backgroundColor;
            _statusPanel.Visible = true;
        }

        private void HideStatus()
        {
            _statusPanel.Visible = false;
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await InitializeWebView();
        }

        private async Task InitializeWebView()
        {
            try
            {
                await webView.EnsureCoreWebView2Async(null);

                // Security settings for WebView2
                webView.CoreWebView2.Settings.AreDevToolsEnabled = false;
                webView.CoreWebView2.Settings.IsScriptEnabled = true;
                webView.CoreWebView2.Settings.AreDefaultScriptDialogsEnabled = false; // Prevent alert/confirm/prompt
                webView.CoreWebView2.Settings.IsWebMessageEnabled = true;
                webView.CoreWebView2.Settings.IsStatusBarEnabled = false;
                webView.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
                webView.CoreWebView2.Settings.AreDevToolsEnabled = true;  // Change to true temporarily
                webView.CoreWebView2.WebMessageReceived += WebView_WebMessageReceived;
                webView.NavigateToString(HtmlContentService.GetMainPageHtml());

                // Wait a bit for the page to fully load
                await Task.Delay(500);

                // Load saved template path
                var settings = _settingsService.LoadSettings();
                if (!string.IsNullOrEmpty(settings.TemplateFilePath) && File.Exists(settings.TemplateFilePath))
                {
                    _templateFilePath = settings.TemplateFilePath;
                    await UpdateTemplatePathDisplay(_templateFilePath);
                }
            }
            catch (Exception ex)
            {
                ShowStatus($"❌ Error initializing WebView2: {ex.Message}", Color.FromArgb(244, 67, 54));
            }
        }

        private string? _excelPassword;
        private string? _templatePassword;

        private async void WebView_WebMessageReceived(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            try
            {
                HideStatus();
                var message = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(e.WebMessageAsJson);
                if (message == null) return;

                if (message.TryGetValue("action", out var actionObj))
                {
                    string action = actionObj?.ToString() ?? "";

                    System.Diagnostics.Debug.WriteLine($"Received action: {action}, Mode: {(_isSettingsMode ? "Settings" : "Main")}");

                    switch (action)
                    {
                        case "loadExcel":
                            if (!_isSettingsMode) await LoadExcelFile();
                            break;
                        case "selectTemplate":
                            if (!_isSettingsMode) await SelectTemplate();
                            break;
                        case "submitPassword":
                            if (!_isSettingsMode) await HandlePasswordSubmit(message);
                            break;
                        case "openSettings":
                            await OpenSettingsPage();
                            break;
                        case "requestMappings":
                            if (_isSettingsMode) await SendMappingsToWebView();
                            break;
                        case "saveSettings":
                            if (_isSettingsMode) await SaveSettingsFromWebView(message);
                            break;
                        case "goBackToMain":
                            await GoBackToMainPage();
                            break;
                        case "requestEmployeeList":
                            if (!_isSettingsMode) await SendEmployeeListToWebView(message);
                            break;
                        case "generateSelectedPayslips":
                            if (!_isSettingsMode) await GenerateSelectedPayslips(message);
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in WebView_WebMessageReceived: {ex}");
                ShowStatus($"❌ Error: {ex.Message}", Color.FromArgb(244, 67, 54));
            }
        }

        private async Task HandlePasswordSubmit(Dictionary<string, object> message)
        {
            if (!message.TryGetValue("fileType", out var fileTypeObj) ||
                !message.TryGetValue("password", out var passwordObj))
            {
                return;
            }

            string fileType = fileTypeObj?.ToString() ?? "";
            string password = passwordObj?.ToString() ?? "";

            if (fileType == "excel")
            {
                _excelPassword = password;
                await RetryLoadExcelWithPassword();
            }
            else if (fileType == "template")
            {
                _templatePassword = password;
                await RetryLoadTemplateWithPassword();
            }

            await Task.CompletedTask;
        }

        private async Task LoadExcelFile()
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "Excel Files (*.xlsx;*.xls)|*.xlsx;*.xls";
                dialog.Title = "Select Excel Salary Sheet";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    _excelFilePath = dialog.FileName;
                    _excelPassword = null; // Reset password
                    _cachedExcelData = null; // Clear cache
                    _cachedMonthYear = null; // Clear cache
                    await TryLoadExcel();
                }
            }
        }

        private async Task TryLoadExcel()
        {
            try
            {
                // Try to read the file to verify it's accessible
                var settings = _settingsService.LoadSettings();
                _cachedExcelData = _excelService.ReadExcelData(_excelFilePath!, settings, _excelPassword);

                // Also extract and cache month/year
                if (!string.IsNullOrEmpty(settings.MonthYearColumn))
                {
                    _cachedMonthYear = _excelService.ExtractMonthYearFromCell(_excelFilePath!, settings.MonthYearColumn, _excelPassword);
                }

                await UpdateExcelPathDisplay(_excelFilePath);
                ShowStatus($"✓ Excel file loaded: {Path.GetFileName(_excelFilePath)} ({_cachedExcelData.Count} employees)", Color.FromArgb(76, 175, 80));
            }
            catch (UnauthorizedAccessException ex) when (ex.Message == "PASSWORD_REQUIRED")
            {
                await RequestPassword("excel", "This salary sheet is password protected. Please enter the password to proceed.");
            }
            catch (Exception ex)
            {
                ShowStatus($"❌ Error loading Excel file: {ex.Message}", Color.FromArgb(244, 67, 54));
                _cachedExcelData = null;
                _cachedMonthYear = null;
            }
        }

        private async Task RetryLoadExcelWithPassword()
        {
            await TryLoadExcel();
        }

        private async Task SelectTemplate()
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "Excel Files (*.xlsx;*.xls)|*.xlsx;*.xls";
                dialog.Title = "Select Excel Pay Slip Template";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    _templateFilePath = dialog.FileName;
                    _templatePassword = null; // Reset password
                    await TryLoadTemplate();
                }
            }
        }

        private async Task TryLoadTemplate()
        {
            try
            {
                // Show loading notification
                await webView.CoreWebView2.ExecuteScriptAsync(
                    "window.chrome.webview.postMessage({ action: 'showLoading', title: '📄 Loading Template', message: 'Please wait while we load your payslip template...' });"
                );

                // Try to open template to verify accessibility
                using (var stream = new FileStream(_templateFilePath!, FileMode.Open, FileAccess.Read))
                {
                    IWorkbook workbook;
                    if (_templateFilePath!.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                    {
                        workbook = new XSSFWorkbook(stream);
                    }
                    else
                    {
                        workbook = new HSSFWorkbook(stream);
                    }
                    workbook.Close();
                }

                // Hide loading notification
                await webView.CoreWebView2.ExecuteScriptAsync(
                    "window.chrome.webview.postMessage({ action: 'hideLoading' });"
                );

                await UpdateTemplatePathDisplay(_templateFilePath);
                SaveTemplatePath(_templateFilePath);
                ShowStatus($"✓ Template loaded: {Path.GetFileName(_templateFilePath)}", Color.FromArgb(76, 175, 80));
            }
            catch (Exception ex) when (ex.Message.Contains("password") || ex.Message.Contains("encrypted"))
            {
                // Hide loading notification
                await webView.CoreWebView2.ExecuteScriptAsync(
                    "window.chrome.webview.postMessage({ action: 'hideLoading' });"
                );
                ShowStatus("❌ This file is password-protected. Please remove the password and try again.", Color.FromArgb(244, 67, 54));
            }
            catch (Exception ex)
            {
                // Hide loading notification
                await webView.CoreWebView2.ExecuteScriptAsync(
                    "window.chrome.webview.postMessage({ action: 'hideLoading' });"
                );
                ShowStatus($"❌ Error loading template: {ex.Message}", Color.FromArgb(244, 67, 54));
            }
        }

        private async Task RetryLoadTemplateWithPassword()
        {
            await TryLoadTemplate();
        }

        private async Task RequestPassword(string fileType, string message)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(new
            {
                action = "showPasswordDialog",
                fileType = fileType,
                message = message
            });

            webView.CoreWebView2.PostWebMessageAsJson(json);
            await Task.CompletedTask;
        }

        private async Task SendEmployeeListToWebView(Dictionary<string, object> message)
        {
            if (string.IsNullOrEmpty(_excelFilePath))
            {
                ShowStatus("❌ Please load an Excel file first", Color.FromArgb(244, 67, 54));
                return;
            }

            if (string.IsNullOrEmpty(_templateFilePath))
            {
                ShowStatus("❌ Please select an Excel template first", Color.FromArgb(244, 67, 54));
                return;
            }

            var settings = _settingsService.LoadSettings();
            if (string.IsNullOrEmpty(settings.MonthYearColumn))
            {
                ShowStatus("❌ Please configure settings first", Color.FromArgb(244, 67, 54));
                return;
            }

            try
            {
                // Use cached data if available, otherwise read from file
                if (_cachedExcelData == null)
                {
                    _cachedExcelData = _excelService.ReadExcelData(_excelFilePath, settings, _excelPassword);

                    if (!string.IsNullOrEmpty(settings.MonthYearColumn))
                    {
                        _cachedMonthYear = _excelService.ExtractMonthYearFromCell(_excelFilePath, settings.MonthYearColumn, _excelPassword);
                    }
                }

                if (_cachedExcelData.Count == 0)
                {
                    ShowStatus("❌ No employee data found in the Excel file", Color.FromArgb(244, 67, 54));
                    return;
                }

                var employeeList = _cachedExcelData.Select((e, index) => new
                {
                    index = index,
                    name = _excelService.GetColumnValue(e, settings.NameColumn),
                    id = _excelService.GetColumnValue(e, settings.EmployeeIDColumn)
                })
                .Where(e => !string.IsNullOrEmpty(e.name))
                .OrderBy(e => e.name)
                .ToList();

                var json = System.Text.Json.JsonSerializer.Serialize(new
                {
                    action = "showEmployeeList",
                    employees = employeeList
                });

                webView.CoreWebView2.PostWebMessageAsJson(json);
            }
            catch (Exception ex)
            {
                ShowStatus($"❌ Error loading employees: {ex.Message}", Color.FromArgb(244, 67, 54));
            }

            await Task.CompletedTask;
        }

        private async Task GenerateSelectedPayslips(Dictionary<string, object> message)
        {
            try
            {
                if (!message.TryGetValue("selectedIndices", out var indicesObj))
                {
                    ShowStatus("❌ No employees selected", Color.FromArgb(244, 67, 54));
                    return;
                }

                var indicesJson = System.Text.Json.JsonSerializer.Serialize(indicesObj);
                var selectedIndices = System.Text.Json.JsonSerializer.Deserialize<List<int>>(indicesJson);

                if (selectedIndices == null || selectedIndices.Count == 0)
                {
                    ShowStatus("❌ No employees selected", Color.FromArgb(244, 67, 54));
                    return;
                }

                bool generatePDF = false;
                bool generateXLSX = false;

                if (message.TryGetValue("generatePDF", out var pdfObj))
                    generatePDF = pdfObj is System.Text.Json.JsonElement pdfElement && pdfElement.GetBoolean();
                if (message.TryGetValue("generateXLSX", out var xlsxObj))
                    generateXLSX = xlsxObj is System.Text.Json.JsonElement xlsxElement && xlsxElement.GetBoolean();

                var settings = _settingsService.LoadSettings();

                // Use cached month/year
                if (_cachedMonthYear == null)
                {
                    _cachedMonthYear = _excelService.ExtractMonthYearFromCell(_excelFilePath!, settings.MonthYearColumn, _excelPassword);
                }

                var (month, year, formattedMonthYear) = _cachedMonthYear.Value;

                if (string.IsNullOrEmpty(month) || string.IsNullOrEmpty(year))
                {
                    ShowStatus("❌ Could not extract date from salary sheet", Color.FromArgb(244, 67, 54));
                    return;
                }

                // Use cached employee data
                if (_cachedExcelData == null)
                {
                    _cachedExcelData = _excelService.ReadExcelData(_excelFilePath!, settings, _excelPassword);
                }

                var employeeData = _cachedExcelData;

                string baseFolder = Directory.GetCurrentDirectory();
                string reportsFolder = Path.Combine(baseFolder, "Reports", year, month);
                Directory.CreateDirectory(reportsFolder);

                int successCount = 0;
                int errorCount = 0;
                using var semaphore = new SemaphoreSlim(MAX_CONCURRENT_EXCEL_PROCESSES);

                foreach (var index in selectedIndices)
                {
                    try
                    {
                        if (index >= employeeData.Count) continue;

                        var employee = employeeData[index];
                        string employeeName = _excelService.GetColumnValue(employee, settings.NameColumn);
                        if (string.IsNullOrEmpty(employeeName)) continue;

                        ShowStatus($"⏳ Processing {successCount + 1} of {selectedIndices.Count}: {employeeName}...", Color.FromArgb(33, 150, 243));
                        Application.DoEvents();

                        string safeEmployeeName = SecurityHelper.SanitizeFileName(employeeName);
                        string fileNameBase = $"{safeEmployeeName} {formattedMonthYear}";

                        if (generateXLSX)
                        {
                            string xlsxPath = Path.Combine(reportsFolder, $"{fileNameBase}.xlsx");
                            if (SecurityHelper.IsPathSafe(reportsFolder, xlsxPath))
                            {
                                _excelService.WriteExcelData(_templateFilePath!, xlsxPath, employee, settings);

                                // Force file release by triggering garbage collection
                                GC.Collect();
                                GC.WaitForPendingFinalizers();

                                // Small delay to ensure file is released
                                await Task.Delay(100);
                            }
                        }

                        if (generatePDF)
                        {
                            await semaphore.WaitAsync();
                            try
                            {
                                string tempXlsxPath = Path.Combine(reportsFolder, $"temp_{Guid.NewGuid():N}.xlsx");
                                string pdfPath = Path.Combine(reportsFolder, $"{fileNameBase}.pdf");

                                if (SecurityHelper.IsPathSafe(reportsFolder, tempXlsxPath) &&
                                    SecurityHelper.IsPathSafe(reportsFolder, pdfPath))
                                {
                                    // Write Excel file
                                    _excelService.WriteExcelData(_templateFilePath!, tempXlsxPath, employee, settings);

                                    // Force garbage collection to release NPOI file handles
                                    GC.Collect();
                                    GC.WaitForPendingFinalizers();
                                    GC.Collect();

                                    // Wait a bit longer for file handle release
                                    await Task.Delay(200);

                                    // Verify file exists and is accessible
                                    if (!File.Exists(tempXlsxPath))
                                    {
                                        throw new FileNotFoundException("Temporary Excel file was not created", tempXlsxPath);
                                    }

                                    // Try to open file to ensure it's released
                                    int retryCount = 0;
                                    while (retryCount < 5)
                                    {
                                        try
                                        {
                                            using (var fs = File.Open(tempXlsxPath, FileMode.Open, FileAccess.Read, FileShare.Read))
                                            {
                                                // File is accessible
                                                break;
                                            }
                                        }
                                        catch (IOException)
                                        {
                                            retryCount++;
                                            await Task.Delay(300);
                                        }
                                    }

                                    // Convert to PDF
                                    ConvertExcelToPdf(tempXlsxPath, pdfPath);

                                    // Clean up temp file
                                    if (File.Exists(tempXlsxPath))
                                    {
                                        try
                                        {
                                            // Wait a bit before deleting
                                            await Task.Delay(200);
                                            File.Delete(tempXlsxPath);
                                        }
                                        catch (IOException ex)
                                        {
                                            // Log but don't fail
                                            System.Diagnostics.Debug.WriteLine($"Could not delete temp file: {ex.Message}");
                                        }
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                System.Diagnostics.Debug.WriteLine($"Error generating PDF for {employeeName}: {ex.Message}");
                                errorCount++;
                                ShowStatus($"⚠️ Error processing {employeeName}: {ex.Message}", Color.FromArgb(255, 152, 0));
                                await Task.Delay(1000); // Show error briefly
                            }
                            finally
                            {
                                semaphore.Release();
                            }
                        }

                        successCount++;
                    }
                    catch (Exception ex)
                    {
                        errorCount++;
                        System.Diagnostics.Debug.WriteLine($"Error processing employee at index {index}: {ex.Message}");
                    }
                }

                string formatText = generatePDF && generateXLSX ? "PDF and XLSX" : generatePDF ? "PDF" : "XLSX";
                string statusMsg = errorCount > 0
                    ? $"✓ Generated {successCount} payslips ({formatText}). {errorCount} failed."
                    : $"✓ Successfully generated {successCount} payslips ({formatText})!";

                ShowStatus(statusMsg, Color.FromArgb(76, 175, 80));

                if (Directory.Exists(reportsFolder))
                {
                    var psi = new ProcessStartInfo
                    {
                        FileName = "explorer.exe",
                        Arguments = $"\"{reportsFolder}\"",
                        UseShellExecute = true
                    };
                    Process.Start(psi);
                }
            }
            catch (Exception ex)
            {
                ShowStatus($"❌ Error generating payslips: {ex.Message}", Color.FromArgb(244, 67, 54));
                System.Diagnostics.Debug.WriteLine($"Fatal error in GenerateSelectedPayslips: {ex}");
            }

            await Task.CompletedTask;
        }

        private async Task OpenSettingsPage()
        {
            try
            {
                _isSettingsMode = true;

                System.Diagnostics.Debug.WriteLine("Navigating to settings page...");

                string html = HtmlContentService.GetSettingsPageHtml();
                System.Diagnostics.Debug.WriteLine($"HTML length: {html.Length}");
                System.Diagnostics.Debug.WriteLine($"HTML starts with: {html.Substring(0, Math.Min(100, html.Length))}");

                webView.NavigateToString(html);

                // Wait for WebView to load and JavaScript to be ready
                await Task.Delay(800);

                System.Diagnostics.Debug.WriteLine("Sending mappings to settings page...");
                // Now send the mappings
                await SendMappingsToWebView();

                System.Diagnostics.Debug.WriteLine("Settings page loaded successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error opening settings page: {ex}");
                ShowStatus($"❌ Error opening settings: {ex.Message}", Color.FromArgb(244, 67, 54));
            }
        }

        private async Task GoBackToMainPage()
        {
            _isSettingsMode = false;
            webView.NavigateToString(HtmlContentService.GetMainPageHtml());

            // Wait for page load and restore template path
            await Task.Delay(500);
            var settings = _settingsService.LoadSettings();
            if (!string.IsNullOrEmpty(settings.TemplateFilePath) && File.Exists(settings.TemplateFilePath))
            {
                await UpdateTemplatePathDisplay(settings.TemplateFilePath);
            }
            if (!string.IsNullOrEmpty(_excelFilePath))
            {
                await UpdateExcelPathDisplay(_excelFilePath);
            }
        }

        private async Task SendMappingsToWebView()
        {
            if (webView?.CoreWebView2 == null)
            {
                ShowStatus("❌ WebView not ready", Color.FromArgb(244, 67, 54));
                return;
            }

            try
            {
                var settings = _settingsService.LoadSettings();

                // Sort mappings alphabetically for display
                var sortedMappings = settings.FieldMappings
                    .OrderBy(m => m.Description)
                    .Select(m => new
                    {
                        Description = m.Description ?? "",
                        SourceColumn = m.SourceColumn ?? "",
                        TargetCell = m.TargetCell ?? "",
                        Tag = m.Tag ?? ""
                    })
                    .ToList();

                var messageData = new
                {
                    action = "loadMappings",
                    mappings = sortedMappings
                };

                var json = System.Text.Json.JsonSerializer.Serialize(messageData);

                System.Diagnostics.Debug.WriteLine($"Sending mappings to WebView: {json}");

                webView.CoreWebView2.PostWebMessageAsJson(json);
            }
            catch (Exception ex)
            {
                ShowStatus($"❌ Error loading settings: {ex.Message}", Color.FromArgb(244, 67, 54));
                System.Diagnostics.Debug.WriteLine($"Error in SendMappingsToWebView: {ex}");
            }

            await Task.CompletedTask;
        }

        private async Task SaveSettingsFromWebView(Dictionary<string, object> message)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"SaveSettingsFromWebView called");

                if (!message.TryGetValue("mappings", out var mappingsObj))
                {
                    await SendSettingsSaveError("No mappings data received");
                    return;
                }

                var mappingsJson = System.Text.Json.JsonSerializer.Serialize(mappingsObj);
                System.Diagnostics.Debug.WriteLine($"Mappings JSON: {mappingsJson}");

                var mappingsList = System.Text.Json.JsonSerializer.Deserialize<List<FieldMapping>>(mappingsJson);

                if (mappingsList == null || mappingsList.Count == 0)
                {
                    await SendSettingsSaveError("Invalid mappings data");
                    return;
                }

                System.Diagnostics.Debug.WriteLine($"Parsed {mappingsList.Count} mappings");

                // Validate mappings
                foreach (var mapping in mappingsList)
                {
                    if (!string.IsNullOrWhiteSpace(mapping.SourceColumn) &&
                        !SecurityHelper.IsValidColumnReference(mapping.SourceColumn))
                    {
                        await SendSettingsSaveError($"Invalid source column format: {mapping.SourceColumn}");
                        return;
                    }

                    if (!string.IsNullOrWhiteSpace(mapping.TargetCell) &&
                        !SecurityHelper.IsValidCellReference(mapping.TargetCell))
                    {
                        await SendSettingsSaveError($"Invalid target cell format: {mapping.TargetCell}");
                        return;
                    }
                }

                var settings = _settingsService.LoadSettings();
                settings.FieldMappings = mappingsList;
                _settingsService.SaveSettings(settings);

                System.Diagnostics.Debug.WriteLine("Settings saved successfully");

                // Send success message
                var json = System.Text.Json.JsonSerializer.Serialize(new { action = "saveSuccess" });
                webView.CoreWebView2.PostWebMessageAsJson(json);

                ShowStatus("✓ Settings saved successfully!", Color.FromArgb(76, 175, 80));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving settings: {ex}");
                await SendSettingsSaveError(ex.Message);
            }

            await Task.CompletedTask;
        }

        private async Task SendSettingsSaveError(string errorMessage)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(new
            {
                action = "saveError",
                message = errorMessage
            });
            webView.CoreWebView2.PostWebMessageAsJson(json);
            ShowStatus($"❌ Error saving settings: {errorMessage}", Color.FromArgb(244, 67, 54));
            await Task.CompletedTask;
        }

        private void SaveTemplatePath(string templatePath)
        {
            var settings = _settingsService.LoadSettings();
            settings.TemplateFilePath = templatePath;
            _settingsService.SaveSettings(settings);
        }

        private async Task UpdateExcelPathDisplay(string? filePath)
        {
            if (webView?.CoreWebView2 != null)
            {
                var json = System.Text.Json.JsonSerializer.Serialize(new { action = "updateExcelPath", path = filePath ?? "" });
                webView.CoreWebView2.PostWebMessageAsJson(json);
                await Task.CompletedTask;
            }
        }

        private async Task UpdateTemplatePathDisplay(string? filePath)
        {
            if (webView?.CoreWebView2 != null)
            {
                var json = System.Text.Json.JsonSerializer.Serialize(new { action = "updateTemplatePath", path = filePath ?? "" });
                webView.CoreWebView2.PostWebMessageAsJson(json);
                await Task.CompletedTask;
            }
        }

        private void ConvertExcelToPdf(string excelPath, string pdfPath)
        {
            Microsoft.Office.Interop.Excel.Application? excelApp = null;
            Microsoft.Office.Interop.Excel.Workbook? workbook = null;
            bool success = false;

            try
            {
                // Validate input paths
                if (!File.Exists(excelPath))
                    throw new FileNotFoundException("Excel file not found", excelPath);

                excelApp = new Microsoft.Office.Interop.Excel.Application
                {
                    Visible = false,
                    DisplayAlerts = false,
                    EnableEvents = false,
                    ScreenUpdating = false,
                    Interactive = false
                };

                // Add timeout protection
                var cts = new CancellationTokenSource(TimeSpan.FromMinutes(2));

                workbook = excelApp.Workbooks.Open(
                    excelPath,
                    ReadOnly: true,
                    IgnoreReadOnlyRecommended: true,
                    Notify: false);

                // Check if cancellation requested
                if (cts.Token.IsCancellationRequested)
                    throw new OperationCanceledException("PDF conversion timeout");

                workbook.ExportAsFixedFormat(
                    Microsoft.Office.Interop.Excel.XlFixedFormatType.xlTypePDF,
                    pdfPath,
                    Microsoft.Office.Interop.Excel.XlFixedFormatQuality.xlQualityStandard,
                    true,
                    false);

                success = true;
            }
            catch (Exception ex)
            {
                throw new Exception($"PDF conversion failed: {ex.Message}", ex);
            }
            finally
            {
                // Ensure proper cleanup even on exception
                if (workbook != null)
                {
                    try
                    {
                        workbook.Close(false);
                    }
                    catch { }

                    try
                    {
                        System.Runtime.InteropServices.Marshal.FinalReleaseComObject(workbook);
                    }
                    catch { }
                    workbook = null;
                }

                if (excelApp != null)
                {
                    try
                    {
                        excelApp.Quit();
                    }
                    catch { }

                    try
                    {
                        System.Runtime.InteropServices.Marshal.FinalReleaseComObject(excelApp);
                    }
                    catch { }
                    excelApp = null;
                }

                // Force garbage collection for COM cleanup
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
            }
        }
    }
}