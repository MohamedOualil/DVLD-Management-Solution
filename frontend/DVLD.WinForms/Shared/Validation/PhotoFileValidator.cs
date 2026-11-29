#nullable enable
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;

namespace DVLD.WinForms.Shared.Validation
{
    public sealed record PhotoFileInput(string? FilePath, long MaxFileSizeBytes);

    public sealed class PhotoFileValidator : AbstractValidator<PhotoFileInput>
    {
        private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".png", ".jpg", ".jpeg", ".webp", ".bmp"
        };

        public PhotoFileValidator()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.FilePath)
                .Must(p => !string.IsNullOrWhiteSpace(p))
                .WithErrorCode("Photo.UnreadableOrEmpty")
                .WithMessage("Selected image file could not be read.")
                .Must(FileExistsAndNonEmpty)
                .WithErrorCode("Photo.UnreadableOrEmpty")
                .WithMessage("Selected image file could not be read.")
                .Must(IsSupportedExtension)
                .WithErrorCode("Photo.UnsupportedFormat")
                .WithMessage("Unsupported image format. Please choose a PNG, JPG, WEBP, or BMP file.")
                .Must((input, path) => TryGetLength(path) <= input.MaxFileSizeBytes)
                .WithErrorCode("Photo.FileTooLarge")
                .WithMessage("Selected image exceeds the 2 MB maximum size.")
                .OverridePropertyName("Photo");
        }

        public static bool IsSupportedExtension(string? filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                return false;

            string extension = Path.GetExtension(filePath);
            return !string.IsNullOrEmpty(extension) && SupportedExtensions.Contains(extension);
        }

        public static string GetMediaType(string? fileNameOrPath)
        {
            if (string.IsNullOrWhiteSpace(fileNameOrPath))
                return "application/octet-stream";

            return Path.GetExtension(fileNameOrPath).ToLowerInvariant() switch
            {
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".webp" => "image/webp",
                ".bmp" => "image/bmp",
                _ => "application/octet-stream"
            };
        }

        public static bool IsValidImageBytes(byte[] bytes, string? extension)
        {
            if (string.Equals(extension, ".webp", StringComparison.OrdinalIgnoreCase))
            {
                return bytes.Length >= 12 &&
                       bytes[0] == 'R' && bytes[1] == 'I' && bytes[2] == 'F' && bytes[3] == 'F' &&
                       bytes[8] == 'W' && bytes[9] == 'E' && bytes[10] == 'B' && bytes[11] == 'P';
            }

            try
            {
                using var ms = new MemoryStream(bytes);
                using var img = Image.FromStream(ms, useEmbeddedColorManagement: false, validateImageData: true);
                return img.Width > 0 && img.Height > 0;
            }
            catch
            {
                return false;
            }
        }

        private static bool FileExistsAndNonEmpty(string? filePath)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(filePath))
                    return false;

                var info = new FileInfo(filePath);
                return info.Exists && info.Length > 0;
            }
            catch
            {
                return false;
            }
        }

        private static long TryGetLength(string? filePath)
        {
            try
            {
                return string.IsNullOrWhiteSpace(filePath) ? 0L : new FileInfo(filePath).Length;
            }
            catch
            {
                return long.MaxValue;
            }
        }
    }
}
