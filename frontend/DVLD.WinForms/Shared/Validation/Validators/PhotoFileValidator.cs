#nullable enable
using FluentValidation;
using System;
using System.Collections.Generic;
using System.IO;

namespace DVLD.WinForms.Shared.Validation.Validators
{
    public sealed record PhotoFileInput(string? FilePath, long MaxFileSizeBytes);

    public sealed class PhotoFileValidator : AbstractValidator<PhotoFileInput>
    {
        public const string UnreadableOrEmptyMessage = "Selected image file could not be read.";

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
                .WithMessage(UnreadableOrEmptyMessage)
                .Must(FileExistsAndNonEmpty)
                .WithErrorCode("Photo.UnreadableOrEmpty")
                .WithMessage(UnreadableOrEmptyMessage)
                .Must(IsSupportedExtension)
                .WithErrorCode("Photo.UnsupportedFormat")
                .WithMessage("Unsupported image format. Please choose a PNG, JPG, WEBP, or BMP file.")
                .Must((input, path) => TryGetLength(path) <= input.MaxFileSizeBytes)
                .WithErrorCode("Photo.FileTooLarge")
                .WithMessage("Selected image exceeds the 2 MB maximum size.")
                .OverridePropertyName("Photo");
        }

        private static bool IsSupportedExtension(string? filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                return false;

            string extension = Path.GetExtension(filePath);
            return !string.IsNullOrEmpty(extension) && SupportedExtensions.Contains(extension);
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
