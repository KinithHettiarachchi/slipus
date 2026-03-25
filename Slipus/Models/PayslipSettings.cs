using System.Collections.Generic;

namespace Slipus.Models
{
    public class PayslipSettings
    {
        // Legacy properties for backward compatibility
        public string MonthYearColumn { get; set; } = string.Empty;
        public string NameColumn { get; set; } = string.Empty;
        public string EmployeeIDColumn { get; set; } = string.Empty;
        public string TemplateFilePath { get; set; } = string.Empty;

        // New dynamic field mappings
        public List<FieldMapping> FieldMappings { get; set; } = new List<FieldMapping>();

        // Helper method to get a mapping by description
        public FieldMapping? GetMapping(string description)
        {
            return FieldMappings.FirstOrDefault(m =>
                m.Description.Equals(description, StringComparison.OrdinalIgnoreCase));
        }

        // Helper method to get a mapping by tag
        public FieldMapping? GetMappingByTag(string tag)
        {
            return FieldMappings.FirstOrDefault(m =>
                m.Tag.Equals(tag, StringComparison.OrdinalIgnoreCase));
        }

        // Helper method to get source column by description
        public string GetSourceColumn(string description)
        {
            return GetMapping(description)?.SourceColumn ?? string.Empty;
        }

        // Helper method to get target cell by description
        public string GetTargetCell(string description)
        {
            return GetMapping(description)?.TargetCell ?? string.Empty;
        }

        // Update legacy properties from tags
        public void UpdateLegacyPropertiesFromTags()
        {
            var nameMapping = GetMappingByTag("NAME");
            if (nameMapping != null)
            {
                NameColumn = nameMapping.SourceColumn;
            }

            var monthMapping = GetMappingByTag("MONTH");
            if (monthMapping != null)
            {
                MonthYearColumn = monthMapping.SourceColumn;
            }

            var idMapping = GetMappingByTag("ID");
            if (idMapping != null)
            {
                EmployeeIDColumn = idMapping.SourceColumn;
            }
        }
    }
}