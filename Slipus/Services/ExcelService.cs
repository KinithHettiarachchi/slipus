using Microsoft.Office.Interop.Excel;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using Slipus.Models;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace Slipus.Services
{
    public class ExcelService
    {
        private IWorkbook OpenWorkbookWithPassword(string filePath, string? password)
        {
            Microsoft.Office.Interop.Excel.Application? excelApp = null;
            Microsoft.Office.Interop.Excel.Workbook? workbook = null;
            string? tempFile = null;

            try
            {
                excelApp = new Microsoft.Office.Interop.Excel.Application
                {
                    DisplayAlerts = false,
                    Visible = false,
                    ScreenUpdating = false
                };

                // Try to open with password
                workbook = excelApp.Workbooks.Open(
                    Filename: filePath,
                    Password: password ?? "",
                    ReadOnly: true,
                    IgnoreReadOnlyRecommended: true
                );

                // Explicitly unprotect if protected
                if (workbook.ProtectStructure || workbook.ProtectWindows)
                {
                    try
                    {
                        workbook.Unprotect(password);
                    }
                    catch { }
                }

                // Unprotect all sheets
                foreach (Microsoft.Office.Interop.Excel.Worksheet sheet in workbook.Worksheets)
                {
                    if (sheet.ProtectContents)
                    {
                        try
                        {
                            sheet.Unprotect(password);
                        }
                        catch { }
                    }
                }

                // Determine format based on original file
                bool isXlsx = filePath.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase);

                // Save to temp file without ANY password
                tempFile = Path.Combine(Path.GetTempPath(), $"temp_{Guid.NewGuid()}{(isXlsx ? ".xlsx" : ".xls")}");

                // Use explicit empty string for passwords to ensure they're removed
                if (isXlsx)
                {
                    workbook.SaveAs(
                        Filename: tempFile,
                        FileFormat: Microsoft.Office.Interop.Excel.XlFileFormat.xlOpenXMLWorkbook,
                        Password: "",
                        WriteResPassword: "",
                        ReadOnlyRecommended: false,
                        CreateBackup: false
                    );
                }
                else
                {
                    workbook.SaveAs(
                        Filename: tempFile,
                        FileFormat: Microsoft.Office.Interop.Excel.XlFileFormat.xlWorkbookNormal,
                        Password: "",
                        WriteResPassword: "",
                        ReadOnlyRecommended: false,
                        CreateBackup: false
                    );
                }

                // Close and cleanup Excel objects BEFORE reading the file
                workbook.Close(false);
                Marshal.FinalReleaseComObject(workbook);
                workbook = null;

                excelApp.Quit();
                Marshal.FinalReleaseComObject(excelApp);
                excelApp = null;

                // Force complete COM cleanup
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();

                // Wait longer for Excel to fully release the file
                System.Threading.Thread.Sleep(1000);

                // Verify file exists and has content
                if (!File.Exists(tempFile))
                {
                    throw new IOException("Temporary file was not created");
                }

                FileInfo fileInfo = new FileInfo(tempFile);
                if (fileInfo.Length == 0)
                {
                    throw new IOException("Temporary file is empty");
                }

                // Read entire file into memory
                byte[] fileBytes = File.ReadAllBytes(tempFile);

                // Delete temp file immediately after reading
                try
                {
                    File.Delete(tempFile);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Could not delete temp file: {ex.Message}");
                }

                tempFile = null;

                // Create memory stream from bytes
                MemoryStream memoryStream = new MemoryStream(fileBytes);

                // Open with NPOI from memory
                try
                {
                    if (isXlsx)
                        return new XSSFWorkbook(memoryStream);
                    else
                        return new HSSFWorkbook(memoryStream);
                }
                catch (Exception ex)
                {
                    memoryStream.Dispose();
                    throw new Exception($"Failed to open decrypted file with NPOI: {ex.Message}", ex);
                }
            }
            catch (COMException ex) when (ex.HResult == unchecked((int)0x800A03EC))
            {
                throw new UnauthorizedAccessException("INCORRECT_PASSWORD");
            }
            catch (COMException ex)
            {
                throw new Exception($"Excel COM error: {ex.Message} (HRESULT: 0x{ex.HResult:X})", ex);
            }
            finally
            {
                // Cleanup
                if (workbook != null)
                {
                    try { workbook.Close(false); } catch { }
                    try { Marshal.FinalReleaseComObject(workbook); } catch { }
                }
                if (excelApp != null)
                {
                    try { excelApp.Quit(); } catch { }
                    try { Marshal.FinalReleaseComObject(excelApp); } catch { }
                }
                if (tempFile != null && File.Exists(tempFile))
                {
                    try { File.Delete(tempFile); } catch { }
                }

                // Final cleanup
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        public List<Dictionary<string, object>> ReadExcelData(string filePath, PayslipSettings settings, string? password = null)
        {
            var data = new List<Dictionary<string, object>>();

            try
            {
                IWorkbook? workbook = null;
                bool passwordProtected = false;

                // First try to open normally with NPOI
                try
                {
                    using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                    {
                        if (filePath.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                        {
                            workbook = new XSSFWorkbook(stream);
                        }
                        else
                        {
                            workbook = new HSSFWorkbook(stream);
                        }
                    }
                }
                catch (ICSharpCode.SharpZipLib.Zip.ZipException ex) when (ex.Message.Contains("EOF in header"))
                {
                    passwordProtected = true;
                }
                catch (Exception ex) when (ex.Message.Contains("password") || ex.Message.Contains("encrypted"))
                {
                    passwordProtected = true;
                }

                // If password protected, try with password
                if (passwordProtected)
                {
                    if (string.IsNullOrEmpty(password))
                    {
                        throw new UnauthorizedAccessException("PASSWORD_REQUIRED");
                    }
                    workbook = OpenWorkbookWithPassword(filePath, password);
                }

                // Ensure workbook is not null
                if (workbook == null)
                {
                    throw new InvalidOperationException("Failed to open workbook");
                }

                // Now process the workbook
                ISheet sheet = workbook.GetSheetAt(0);
                if (sheet == null)
                {
                    workbook.Close();
                    return data;
                }

                int startRow = 1;
                for (int i = startRow; i <= sheet.LastRowNum; i++)
                {
                    IRow row = sheet.GetRow(i);
                    if (row == null) continue;

                    // Check column A (index 0) - must be a number < 100
                    ICell columnACell = row.GetCell(0);
                    if (!IsValidEmployeeRow(columnACell))
                    {
                        continue; // Skip this row
                    }

                    var rowData = new Dictionary<string, object>();
                    bool hasData = false;

                    foreach (var mapping in settings.FieldMappings)
                    {
                        if (string.IsNullOrEmpty(mapping.SourceColumn)) continue;

                        string value = GetCellValueFromMapping(sheet, mapping.SourceColumn, i);

                        if (!string.IsNullOrEmpty(value))
                        {
                            hasData = true;
                        }

                        rowData[mapping.SourceColumn] = value;
                    }

                    if (hasData)
                    {
                        data.Add(rowData);
                    }
                }

                workbook.Close();
            }
            catch (UnauthorizedAccessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error reading Excel file: {ex.Message}", ex);
            }

            return data;
        }

        private bool IsValidEmployeeRow(ICell? cell)
        {
            if (cell == null)
                return false;

            try
            {
                // Check if the cell is numeric
                if (cell.CellType == CellType.Numeric)
                {
                    double value = cell.NumericCellValue;
                    return value < 100 && value >= 0; // Must be a positive number less than 100
                }

                // Try to parse as number if it's a string
                if (cell.CellType == CellType.String)
                {
                    string strValue = cell.StringCellValue?.Trim() ?? string.Empty;
                    if (double.TryParse(strValue, NumberStyles.Any, CultureInfo.InvariantCulture, out double value))
                    {
                        return value < 100 && value >= 0;
                    }
                }

                // Check if it's a formula that results in a number
                if (cell.CellType == CellType.Formula)
                {
                    try
                    {
                        if (cell.CachedFormulaResultType == CellType.Numeric)
                        {
                            double value = cell.NumericCellValue;
                            return value < 100 && value >= 0;
                        }
                    }
                    catch
                    {
                        return false;
                    }
                }

                return false;
            }
            catch
            {
                return false;
            }
        }

        public (string month, string year, string formatted) ExtractMonthYearFromCell(string filePath, string cellReference, string? password = null)
        {
            try
            {
                IWorkbook? workbook = null;
                bool passwordProtected = false;

                // First try to open normally
                try
                {
                    using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                    {
                        if (filePath.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                        {
                            workbook = new XSSFWorkbook(stream);
                        }
                        else
                        {
                            workbook = new HSSFWorkbook(stream);
                        }
                    }
                }
                catch (ICSharpCode.SharpZipLib.Zip.ZipException ex) when (ex.Message.Contains("EOF in header"))
                {
                    passwordProtected = true;
                }
                catch (Exception ex) when (ex.Message.Contains("password") || ex.Message.Contains("encrypted"))
                {
                    passwordProtected = true;
                }

                // If password protected, try with password
                if (passwordProtected)
                {
                    if (string.IsNullOrEmpty(password))
                    {
                        throw new UnauthorizedAccessException("PASSWORD_REQUIRED");
                    }
                    workbook = OpenWorkbookWithPassword(filePath, password);
                }

                if (workbook == null)
                {
                    throw new InvalidOperationException("Failed to open workbook");
                }

                ISheet sheet = workbook.GetSheetAt(0);
                if (sheet == null)
                {
                    workbook.Close();
                    return (string.Empty, string.Empty, string.Empty);
                }

                var (col, row) = ParseCellReference(cellReference);
                IRow excelRow = sheet.GetRow(row);
                if (excelRow == null)
                {
                    workbook.Close();
                    return (string.Empty, string.Empty, string.Empty);
                }

                ICell cell = excelRow.GetCell(col);
                if (cell == null)
                {
                    workbook.Close();
                    return (string.Empty, string.Empty, string.Empty);
                }

                string cellValue = GetCellValue(cell);
                workbook.Close();

                return ParseMonthYear(cellValue);
            }
            catch (UnauthorizedAccessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error extracting month/year: {ex.Message}", ex);
            }
        }

        private bool IsSpecificCellReference(string reference)
        {
            return Regex.IsMatch(reference.Trim(), @"^[A-Za-z]+\d+$");
        }

        private (int column, int row) ParseCellReference(string cellRef)
        {
            var match = Regex.Match(cellRef.Trim(), @"^([A-Za-z]+)(\d+)$");
            if (match.Success)
            {
                string columnPart = match.Groups[1].Value;
                int rowPart = int.Parse(match.Groups[2].Value) - 1;

                // Validate that row is not negative
                if (rowPart < 0)
                {
                    throw new ArgumentException($"Invalid cell reference (row must be >= 1): {cellRef}");
                }

                int columnIndex = ColumnNameToNumber(columnPart);

                // Validate that column index is not negative
                if (columnIndex < 0)
                {
                    throw new ArgumentException($"Invalid cell reference (invalid column): {cellRef}");
                }

                return (columnIndex, rowPart);
            }
            throw new ArgumentException($"Invalid cell reference: {cellRef}");
        }

        private string GetCellValueFromMapping(ISheet sheet, string mapping, int rowIndex)
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(mapping))
            {
                return string.Empty;
            }

            // Validate row index
            if (rowIndex < 0)
            {
                return string.Empty;
            }

            if (mapping.Contains(","))
            {
                var columns = mapping.Split(',');
                double sum = 0;

                foreach (var col in columns)
                {
                    string trimmedCol = col.Trim();
                    if (string.IsNullOrWhiteSpace(trimmedCol))
                    {
                        continue;
                    }

                    if (IsSpecificCellReference(trimmedCol))
                    {
                        try
                        {
                            var (colIdx, rowIdx) = ParseCellReference(trimmedCol);
                            if (rowIdx < 0 || colIdx < 0)
                            {
                                continue;
                            }

                            IRow row = sheet.GetRow(rowIdx);
                            if (row != null)
                            {
                                ICell cell = row.GetCell(colIdx);
                                if (cell != null && double.TryParse(GetCellValue(cell), NumberStyles.Any, CultureInfo.InvariantCulture, out double val))
                                {
                                    sum += val;
                                }
                            }
                        }
                        catch (ArgumentException)
                        {
                            // Invalid cell reference, skip it
                            continue;
                        }
                    }
                    else
                    {
                        int colIndex = ColumnNameToNumber(trimmedCol);
                        if (colIndex < 0)
                        {
                            continue;
                        }

                        IRow row = sheet.GetRow(rowIndex);
                        if (row != null)
                        {
                            ICell cell = row.GetCell(colIndex);
                            if (cell != null && double.TryParse(GetCellValue(cell), NumberStyles.Any, CultureInfo.InvariantCulture, out double val))
                            {
                                sum += val;
                            }
                        }
                    }
                }

                return sum.ToString("F2", CultureInfo.InvariantCulture);
            }
            else if (IsSpecificCellReference(mapping))
            {
                try
                {
                    var (colIdx, rowIdx) = ParseCellReference(mapping);
                    if (rowIdx < 0 || colIdx < 0)
                    {
                        return string.Empty;
                    }

                    IRow row = sheet.GetRow(rowIdx);
                    if (row != null)
                    {
                        ICell cell = row.GetCell(colIdx);
                        if (cell != null)
                        {
                            return GetCellValue(cell);
                        }
                    }
                }
                catch (ArgumentException)
                {
                    // Invalid cell reference
                    return string.Empty;
                }
                return string.Empty;
            }
            else
            {
                int colIndex = ColumnNameToNumber(mapping);
                if (colIndex < 0)
                {
                    return string.Empty;
                }

                IRow row = sheet.GetRow(rowIndex);
                if (row != null)
                {
                    ICell cell = row.GetCell(colIndex);
                    if (cell != null)
                    {
                        return GetCellValue(cell);
                    }
                }
                return string.Empty;
            }
        }

        private int ColumnNameToNumber(string columnName)
        {
            if (string.IsNullOrWhiteSpace(columnName)) return -1;  // Changed from 0 to -1 to indicate error

            columnName = columnName.ToUpper().Trim();

            // Validate that all characters are letters
            if (!Regex.IsMatch(columnName, @"^[A-Z]+$"))
            {
                return -1;
            }

            int sum = 0;

            for (int i = 0; i < columnName.Length; i++)
            {
                sum *= 26;
                sum += (columnName[i] - 'A' + 1);
            }

            return sum - 1;
        }

        private string GetCellValue(ICell cell)
        {
            if (cell == null) return string.Empty;

            try
            {
                switch (cell.CellType)
                {
                    case CellType.Numeric:
                        if (DateUtil.IsCellDateFormatted(cell))
                        {
                            try
                            {
                                DateTime? dateValue = cell.DateCellValue;
                                if (dateValue.HasValue)
                                {
                                    return dateValue.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                }
                                else
                                {
                                    double numValue = cell.NumericCellValue;
                                    return numValue.ToString(CultureInfo.InvariantCulture);
                                }
                            }
                            catch
                            {
                                double numValue = cell.NumericCellValue;
                                return numValue.ToString(CultureInfo.InvariantCulture);
                            }
                        }
                        return cell.NumericCellValue.ToString(CultureInfo.InvariantCulture);

                    case CellType.String:
                        return cell.StringCellValue ?? string.Empty;

                    case CellType.Boolean:
                        return cell.BooleanCellValue.ToString();

                    case CellType.Formula:
                        try
                        {
                            switch (cell.CachedFormulaResultType)
                            {
                                case CellType.Numeric:
                                    if (DateUtil.IsCellDateFormatted(cell))
                                    {
                                        DateTime? dateValue = cell.DateCellValue;
                                        if (dateValue.HasValue)
                                        {
                                            return dateValue.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                        }
                                        return cell.NumericCellValue.ToString(CultureInfo.InvariantCulture);
                                    }
                                    return cell.NumericCellValue.ToString(CultureInfo.InvariantCulture);

                                case CellType.String:
                                    return cell.StringCellValue ?? string.Empty;

                                case CellType.Boolean:
                                    return cell.BooleanCellValue.ToString();

                                default:
                                    return cell.ToString() ?? string.Empty;
                            }
                        }
                        catch
                        {
                            try
                            {
                                return cell.ToString() ?? string.Empty;
                            }
                            catch
                            {
                                return string.Empty;
                            }
                        }

                    case CellType.Blank:
                        return string.Empty;

                    case CellType.Error:
                        return string.Empty;

                    default:
                        return cell.ToString() ?? string.Empty;
                }
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        public string GetColumnValue(Dictionary<string, object> employeeData, string columnMapping)
        {
            if (employeeData.TryGetValue(columnMapping, out var value))
            {
                return value?.ToString() ?? string.Empty;
            }
            return string.Empty;
        }

        public void WriteExcelData(string templatePath, string outputPath, Dictionary<string, object> employeeData, PayslipSettings settings)
        {
            using (var stream = new FileStream(templatePath, FileMode.Open, FileAccess.Read))
            {
                IWorkbook workbook;

                if (templatePath.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                {
                    workbook = new XSSFWorkbook(stream);
                }
                else
                {
                    workbook = new HSSFWorkbook(stream);
                }

                ISheet sheet = workbook.GetSheetAt(0);

                foreach (var mapping in settings.FieldMappings)
                {
                    if (string.IsNullOrEmpty(mapping.TargetCell) || string.IsNullOrEmpty(mapping.SourceColumn))
                        continue;

                    var (colIdx, rowIdx) = ParseCellReference(mapping.TargetCell);

                    IRow row = sheet.GetRow(rowIdx) ?? sheet.CreateRow(rowIdx);
                    ICell cell = row.GetCell(colIdx) ?? row.CreateCell(colIdx);

                    string value = GetColumnValue(employeeData, mapping.SourceColumn);

                    // Set cell value with appropriate type, passing mapping tag
                    SetCellValueWithType(cell, value, mapping.Tag);
                }   

                using (var outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    workbook.Write(outputStream, false);
                }

                workbook.Close();
            }
        }

        private void SetCellValueWithType(ICell cell, string value, string tag = "")
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                cell.SetCellValue(string.Empty);
                return;
            }

            // Check if this is a MONTH field and the value is a date
            if (!string.IsNullOrEmpty(tag) && tag.Equals("MONTH", StringComparison.OrdinalIgnoreCase))
            {
                // Try to parse the value as a date and convert to "Month Year" format
                var (month, year, formatted) = ParseMonthYear(value);
                if (!string.IsNullOrEmpty(formatted))
                {
                    // Set cell type to STRING first to prevent any conversion
                    cell.SetCellType(CellType.String);

                    // Create text format style
                    ICellStyle textStyle = cell.Sheet.Workbook.CreateCellStyle();
                    IDataFormat format = cell.Sheet.Workbook.CreateDataFormat();
                    textStyle.DataFormat = format.GetFormat("@"); // "@" means text format in Excel

                    // Copy existing formatting properties if any (font, borders, etc.)
                    if (cell.CellStyle != null && cell.CellStyle.Index > 0)
                    {
                        ICellStyle existingStyle = cell.CellStyle;

                        // Copy font
                        textStyle.CloneStyleFrom(existingStyle);

                        // Override data format to text
                        textStyle.DataFormat = format.GetFormat("@");
                    }

                    cell.CellStyle = textStyle;

                    // Set as string value with explicit type
                    cell.SetCellValue(formatted);
                    cell.SetCellType(CellType.String);

                    return;
                }
            }

            // Check if it's a month/year format string (e.g., "February 2025") - keep as string
            if (IsMonthYearFormat(value))
            {
                // Set cell type to STRING first to prevent any conversion
                cell.SetCellType(CellType.String);

                // Create text format style
                ICellStyle textStyle = cell.Sheet.Workbook.CreateCellStyle();
                IDataFormat format = cell.Sheet.Workbook.CreateDataFormat();
                textStyle.DataFormat = format.GetFormat("@"); // "@" means text format in Excel

                // Copy existing formatting properties if any (font, borders, etc.)
                if (cell.CellStyle != null && cell.CellStyle.Index > 0)
                {
                    ICellStyle existingStyle = cell.CellStyle;

                    // Copy font
                    textStyle.CloneStyleFrom(existingStyle);

                    // Override data format to text
                    textStyle.DataFormat = format.GetFormat("@");
                }

                cell.CellStyle = textStyle;

                // Set as string value with explicit type
                cell.SetCellValue(value);
                cell.SetCellType(CellType.String);

                return;
            }

            // Try to parse as double (number)
            if (double.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out double numericValue))
            {
                cell.SetCellValue(numericValue);
                return;
            }

            // Try to parse as DateTime (but not month/year strings)
            if (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dateValue))
            {
                // Only set as date if it includes day information (not just month/year)
                if (value.Contains('/') || value.Contains('-') || char.IsDigit(value[0]))
                {
                    cell.SetCellValue(dateValue);
                    return;
                }
            }

            // Try to parse as boolean
            if (bool.TryParse(value, out bool boolValue))
            {
                cell.SetCellValue(boolValue);
                return;
            }

            // Default to string
            cell.SetCellValue(value);
        }

        private bool IsMonthYearFormat(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            value = value.Trim();

            // Check if it matches "MonthName Year" pattern (e.g., "February 2025")
            var monthYearPattern = @"^(January|February|March|April|May|June|July|August|September|October|November|December)\s+\d{4}$";
            if (Regex.IsMatch(value, monthYearPattern, RegexOptions.IgnoreCase))
                return true;

            // Check if it matches date formats (e.g., "2025-02-21", "21/02/2025", etc.)
            var datePatterns = new[]
            {
                @"^\d{4}[-/]\d{1,2}[-/]\d{1,2}$",  // YYYY-MM-DD or YYYY/MM/DD
                @"^\d{1,2}[-/]\d{1,2}[-/]\d{4}$",  // DD-MM-YYYY, MM-DD-YYYY, DD/MM/YYYY, MM/DD/YYYY
                @"^\d{4}[-/]\d{1,2}$",             // YYYY-MM or YYYY/MM
                @"^\d{1,2}[-/]\d{4}$"              // MM-YYYY or MM/YYYY
            };

            foreach (var pattern in datePatterns)
            {
                if (Regex.IsMatch(value, pattern))
                    return true;
            }

            return false;
        }

        private (string month, string year, string formatted) ParseMonthYear(string cellValue)
        {
            if (string.IsNullOrEmpty(cellValue))
                return (string.Empty, string.Empty, string.Empty);

            var patterns = new[]
            {
                @"(\d{4})[/-](\d{1,2})",
                @"(\d{1,2})[/-](\d{4})",
                @"(January|February|March|April|May|June|July|August|September|October|November|December)\s+(\d{4})",
                @"(Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec)\s+(\d{4})"
            };

            foreach (var pattern in patterns)
            {
                var match = Regex.Match(cellValue, pattern, RegexOptions.IgnoreCase);
                if (match.Success)
                {
                    string part1 = match.Groups[1].Value;
                    string part2 = match.Groups[2].Value;

                    if (int.TryParse(part1, out int num1) && int.TryParse(part2, out int num2))
                    {
                        int monthNum;
                        int yearNum;

                        if (num1 > 12)
                        {
                            // num1 is year, num2 is month
                            yearNum = num1;
                            monthNum = num2;
                        }
                        else
                        {
                            // num1 is month, num2 is year
                            monthNum = num1;
                            yearNum = num2;
                        }

                        string monthName = NumberToMonthName(monthNum);
                        string year = yearNum.ToString(CultureInfo.InvariantCulture);
                        string formatted = $"{monthName} {year}";

                        return (monthName, year, formatted);
                    }
                    else
                    {
                        string monthName = NormalizeMonthName(part1);
                        string year = part2;
                        string formatted = $"{monthName} {year}";

                        return (monthName, year, formatted);
                    }
                }
            }

            return (string.Empty, string.Empty, string.Empty);
        }

        private string NumberToMonthName(int month)
        {
            return month switch
            {
                1 => "January",
                2 => "February",
                3 => "March",
                4 => "April",
                5 => "May",
                6 => "June",
                7 => "July",
                8 => "August",
                9 => "September",
                10 => "October",
                11 => "November",
                12 => "December",
                _ => string.Empty
            };
        }

        private string NormalizeMonthName(string monthName)
        {
            // Normalize abbreviated month names to full names
            var monthMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                {"January", "January"}, {"Jan", "January"},
                {"February", "February"}, {"Feb", "February"},
                {"March", "March"}, {"Mar", "March"},
                {"April", "April"}, {"Apr", "April"},
                {"May", "May"},
                {"June", "June"}, {"Jun", "June"},
                {"July", "July"}, {"Jul", "July"},
                {"August", "August"}, {"Aug", "August"},
                {"September", "September"}, {"Sep", "September"},
                {"October", "October"}, {"Oct", "October"},
                {"November", "November"}, {"Nov", "November"},
                {"December", "December"}, {"Dec", "December"}
            };

            return monthMap.TryGetValue(monthName, out string? fullName) ? fullName : monthName;
        }
    }
}