using System.Text.Json;
using System.Security.Cryptography;
using System.Text;
using Slipus.Models;

namespace Slipus.Services
{
    public class SettingsService
    {
        private readonly string _settingsFilePath;
        private readonly string _checksumFilePath;

        public SettingsService()
        {
            string appFolder = AppDomain.CurrentDomain.BaseDirectory;
            _settingsFilePath = Path.Combine(appFolder, "settings.json");
            _checksumFilePath = Path.Combine(appFolder, ".settings.hash");
        }

        public PayslipSettings LoadSettings()
        {
            if (!File.Exists(_settingsFilePath))
            {
                return GetDefaultSettings();
            }

            try
            {
                string json = File.ReadAllText(_settingsFilePath);

                // Verify integrity if checksum exists
                if (File.Exists(_checksumFilePath))
                {
                    string storedHash = File.ReadAllText(_checksumFilePath);
                    string currentHash = ComputeHash(json);

                    if (storedHash != currentHash)
                    {
                        // Settings file may have been tampered with
                        // Log warning and return defaults
                        return GetDefaultSettings();
                    }
                }

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    AllowTrailingCommas = true,
                    ReadCommentHandling = JsonCommentHandling.Skip
                };

                var settings = JsonSerializer.Deserialize<PayslipSettings>(json, options);

                if (settings == null || settings.FieldMappings.Count == 0)
                {
                    return GetDefaultSettings();
                }

                // Validate all field mappings
                foreach (var mapping in settings.FieldMappings.ToList())
                {
                    if (!SecurityHelper.IsValidColumnReference(mapping.SourceColumn) ||
                        !SecurityHelper.IsValidCellReference(mapping.TargetCell))
                    {
                        settings.FieldMappings.Remove(mapping);
                    }
                }

                settings.UpdateLegacyPropertiesFromTags();
                return settings;
            }
            catch
            {
                return GetDefaultSettings();
            }
        }

        public void SaveSettings(PayslipSettings settings)
        {
            settings.UpdateLegacyPropertiesFromTags();

            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(settings, options);

            // Write settings
            File.WriteAllText(_settingsFilePath, json);

            // Write integrity checksum
            string hash = ComputeHash(json);
            File.WriteAllText(_checksumFilePath, hash);
        }

        private string ComputeHash(string content)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(content));
                return Convert.ToBase64String(hashBytes);
            }
        }

        private PayslipSettings GetDefaultSettings()
        {
            var settings = new PayslipSettings
            {
                FieldMappings = new List<FieldMapping>
                {
                    new FieldMapping { Description = "Month & Year", SourceColumn = "C2", TargetCell = "F7", Tag = "MONTH" },
                    new FieldMapping { Description = "Name", SourceColumn = "B", TargetCell = "C8", Tag = "NAME" },
                    new FieldMapping { Description = "Employee ID", SourceColumn = "A", TargetCell = "C7", Tag = "ID" },
                    new FieldMapping { Description = "Designation", SourceColumn = "C", TargetCell = "C9", Tag = "" },
                    new FieldMapping { Description = "EPF Number", SourceColumn = "D", TargetCell = "J7", Tag = "" },
                    new FieldMapping { Description = "Basic Salary", SourceColumn = "H", TargetCell = "E12", Tag = "" },
                    new FieldMapping { Description = "Travel Allowance", SourceColumn = "I", TargetCell = "E13", Tag = "" },
                    new FieldMapping { Description = "Living Allowance", SourceColumn = "J,K", TargetCell = "E14", Tag = "" },
                    new FieldMapping { Description = "Gross Total", SourceColumn = "L", TargetCell = "E21", Tag = "" },
                    new FieldMapping { Description = "Staff Loan", SourceColumn = "U", TargetCell = "J12", Tag = "" },
                    new FieldMapping { Description = "Salary Advance", SourceColumn = "-", TargetCell = "J13", Tag = "" },
                    new FieldMapping { Description = "No Pay", SourceColumn = "-", TargetCell = "J14", Tag = "" },
                    new FieldMapping { Description = "EPF (8%)", SourceColumn = "M", TargetCell = "J15", Tag = "" },
                    new FieldMapping { Description = "APIT", SourceColumn = "P", TargetCell = "J16", Tag = "" },
                    new FieldMapping { Description = "Farewell", SourceColumn = "S", TargetCell = "J17", Tag = "" },
                    new FieldMapping { Description = "Insurance", SourceColumn = "-", TargetCell = "J18", Tag = "" },
                    new FieldMapping { Description = "Stamp Duty", SourceColumn = "Q", TargetCell = "J19", Tag = "" },
                    new FieldMapping { Description = "Club Aexis", SourceColumn = "R", TargetCell = "J20", Tag = "" },
                    new FieldMapping { Description = "Total Deductions", SourceColumn = "W", TargetCell = "J21", Tag = "" },
                    new FieldMapping { Description = "Net Payable", SourceColumn = "X", TargetCell = "E23", Tag = "" },
                    new FieldMapping { Description = "EPF Contribution (12%)", SourceColumn = "N", TargetCell = "E25", Tag = "" },
                    new FieldMapping { Description = "ETF Contribution (3%)", SourceColumn = "O", TargetCell = "F25", Tag = "" }
                }
            };

            settings.UpdateLegacyPropertiesFromTags();
            return settings;
        }
    }
}