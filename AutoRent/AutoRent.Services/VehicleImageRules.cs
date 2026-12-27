using AutoRent.Model.Exceptions;

namespace AutoRent.Services
{
    public static class VehicleImageRules
    {
        public const int MaxFileSizeBytes = 5 * 1024 * 1024;

        private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            "image/jpeg",
            "image/jpg",
            "image/png",
            "image/webp"
        };

        public static string ValidateAndNormalize(string fileName, string? contentType, byte[] content)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                throw new ClinetException("Image file name is required.");
            }

            if (fileName.Length > 100)
            {
                throw new ClinetException("Image file name cannot exceed 100 characters.");
            }

            if (content == null || content.Length == 0)
            {
                throw new ClinetException("Image file is required.");
            }

            if (content.Length > MaxFileSizeBytes)
            {
                throw new ClinetException("Image file cannot exceed 5 MB.");
            }

            var declaredType = NormalizeContentType(contentType);
            if (!AllowedContentTypes.Contains(declaredType))
            {
                throw new ClinetException("Image MIME type must be JPEG, PNG or WEBP.");
            }

            var detectedType = DetectContentType(content);
            if (detectedType == null)
            {
                throw new ClinetException("Image content does not match a supported image format.");
            }

            if (!ContentTypesMatch(declaredType, detectedType))
            {
                throw new ClinetException("Image MIME type does not match the file content.");
            }

            return detectedType;
        }

        private static string NormalizeContentType(string? contentType)
        {
            if (string.IsNullOrWhiteSpace(contentType))
            {
                return string.Empty;
            }

            var value = contentType.Split(';')[0].Trim().ToLowerInvariant();
            return value == "image/jpg" ? "image/jpeg" : value;
        }

        private static string? DetectContentType(byte[] content)
        {
            if (content.Length >= 3 && content[0] == 0xFF && content[1] == 0xD8 && content[2] == 0xFF)
            {
                return "image/jpeg";
            }

            if (content.Length >= 8
                && content[0] == 0x89
                && content[1] == 0x50
                && content[2] == 0x4E
                && content[3] == 0x47
                && content[4] == 0x0D
                && content[5] == 0x0A
                && content[6] == 0x1A
                && content[7] == 0x0A)
            {
                return "image/png";
            }

            if (content.Length >= 12
                && content[0] == (byte)'R'
                && content[1] == (byte)'I'
                && content[2] == (byte)'F'
                && content[3] == (byte)'F'
                && content[8] == (byte)'W'
                && content[9] == (byte)'E'
                && content[10] == (byte)'B'
                && content[11] == (byte)'P')
            {
                return "image/webp";
            }

            return null;
        }

        private static bool ContentTypesMatch(string declaredType, string detectedType)
        {
            var normalizedDeclared = declaredType == "image/jpg" ? "image/jpeg" : declaredType;
            return string.Equals(normalizedDeclared, detectedType, StringComparison.OrdinalIgnoreCase);
        }
    }
}
