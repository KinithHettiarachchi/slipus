using System.Text.RegularExpressions;

namespace Slipus.Services
{
    public static class SecurityHelper
    {
        private static readonly Regex InvalidFileNameChars = new Regex(
            $"[{Regex.Escape(new string(Path.GetInvalidFileNameChars()))}]",
            RegexOptions.Compiled);

        private static readonly Regex InvalidPathChars = new Regex(
            $"[{Regex.Escape(new string(Path.GetInvalidPathChars()))}]",
            RegexOptions.Compiled);

        /// <summary>
        /// Sanitizes a file name by removing invalid characters
        /// </summary>
        public static string SanitizeFileName(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return "unnamed";

            // Remove invalid characters
            string sanitized = InvalidFileNameChars.Replace(fileName, "_");

            // Remove leading/trailing dots and spaces
            sanitized = sanitized.Trim('.', ' ');

            // Limit length
            if (sanitized.Length > 200)
                sanitized = sanitized.Substring(0, 200);

            // Ensure not empty after sanitization
            if (string.IsNullOrWhiteSpace(sanitized))
                sanitized = "unnamed";

            return sanitized;
        }

        /// <summary>
        /// Validates that a path is within the allowed base directory
        /// </summary>
        public static bool IsPathSafe(string basePath, string targetPath)
        {
            try
            {
                string fullBasePath = Path.GetFullPath(basePath);
                string fullTargetPath = Path.GetFullPath(targetPath);

                return fullTargetPath.StartsWith(fullBasePath, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Validates that a file path is safe to use
        /// </summary>
        public static bool ValidateFilePath(string filePath, out string? error)
        {
            error = null;

            if (string.IsNullOrWhiteSpace(filePath))
            {
                error = "File path cannot be empty";
                return false;
            }

            try
            {
                // Check for path traversal attempts
                string fullPath = Path.GetFullPath(filePath);
                if (filePath.Contains("..") || filePath.Contains("~"))
                {
                    error = "Invalid path: Path traversal detected";
                    return false;
                }

                // Validate extension
                string ext = Path.GetExtension(filePath).ToLowerInvariant();
                if (ext != ".xlsx" && ext != ".xls" && ext != ".pdf")
                {
                    error = "Invalid file extension. Only .xlsx, .xls, and .pdf are allowed";
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                error = $"Invalid file path: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Validates Excel cell reference format
        /// </summary>
        public static bool IsValidCellReference(string cellRef)
        {
            if (string.IsNullOrWhiteSpace(cellRef))
                return false;

            // Allow cell references like A1, B10, AA100, or ranges like A1:B10
            var cellPattern = new Regex(@"^[A-Z]{1,3}\d{1,7}(:[A-Z]{1,3}\d{1,7})?$", RegexOptions.IgnoreCase);
            return cellPattern.IsMatch(cellRef);
        }

        /// <summary>
        /// Validates Excel column reference format
        /// </summary>
        public static bool IsValidColumnReference(string columnRef)
        {
            if (string.IsNullOrWhiteSpace(columnRef))
                return false;

            // Allow single columns (A, B, AA), multiple columns (A,B,C), cell reference (A1), or dash (-)
            if (columnRef == "-")
                return true;

            // Split by comma for multiple columns
            var parts = columnRef.Split(',', StringSplitOptions.RemoveEmptyEntries);
            foreach (var part in parts)
            {
                string trimmed = part.Trim();
                // Allow column letters (A-ZZZ) or cell references (A1-ZZZ9999999)
                if (!Regex.IsMatch(trimmed, @"^[A-Z]{1,3}(\d{1,7})?$", RegexOptions.IgnoreCase))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Limits file size to prevent DoS attacks
        /// </summary>
        public static bool ValidateFileSize(string filePath, long maxSizeInMB = 50)
        {
            try
            {
                var fileInfo = new FileInfo(filePath);
                long maxSizeInBytes = maxSizeInMB * 1024 * 1024;
                return fileInfo.Length <= maxSizeInBytes;
            }
            catch
            {
                return false;
            }
        }
    }
}