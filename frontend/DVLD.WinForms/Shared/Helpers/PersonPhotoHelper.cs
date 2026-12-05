#nullable enable
using DVLD.WinForms.Shared.Validation.Validators;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace DVLD.WinForms.Shared.Helpers
{
    public sealed record PhotoSelectionResult(
        bool IsCancelled,
        bool IsSuccess,
        string? FilePath,
        byte[]? Bytes,
        string? ErrorMessage)
    {
        public static PhotoSelectionResult Cancelled() => new(true, false, null, null, null);
        public static PhotoSelectionResult Failure(string errorMessage) => new(false, false, null, null, errorMessage);
        public static PhotoSelectionResult Success(string filePath, byte[] bytes) => new(false, true, filePath, bytes, null);
    }

    /// <summary>
    /// Centralizes citizen/profile photo picking, validation, media-type lookup,
    /// and PictureBox loading/clearing.
    /// </summary>
    public static class PersonPhotoHelper
    {
        public const long MaxFileSizeBytes = 2 * 1024 * 1024;
        public const string FileDialogFilter = "Image Files (*.png;*.jpg;*.jpeg;*.webp;*.bmp)|*.png;*.jpg;*.jpeg;*.webp;*.bmp";
        private const string InvalidImageContentMessage = "Selected file is not a valid image.";

        private static readonly PhotoFileValidator PhotoValidator = new();

        private static readonly Image CachedDefaultAvatar = Properties.Resources.DefaultAvatar;

        public static Image DefaultAvatar => CachedDefaultAvatar;

        public static string? BrowsePhotoFile(IWin32Window? owner = null, string title = "Select Photo")
        {
            using var dialog = new OpenFileDialog
            {
                Title = title,
                Filter = FileDialogFilter,
                Multiselect = false,
                CheckFileExists = true
            };

            DialogResult result = owner is null ? dialog.ShowDialog() : dialog.ShowDialog(owner);
            return result == DialogResult.OK ? dialog.FileName : null;
        }

        public static PhotoSelectionResult PickPhoto(IWin32Window? owner = null, string title = "Select Photo")
        {
            string? selectedFile = BrowsePhotoFile(owner, title);
            return selectedFile is null
                ? PhotoSelectionResult.Cancelled()
                : ValidateAndReadFile(selectedFile);
        }

        public static PhotoSelectionResult ValidateAndReadFile(string? filePath)
        {
            var validation = PhotoValidator.Validate(new PhotoFileInput(filePath, MaxFileSizeBytes));
            if (!validation.IsValid)
                return PhotoSelectionResult.Failure(validation.Errors[0].ErrorMessage);

            byte[]? bytes = TryReadFileBytes(filePath);
            if (bytes is null || bytes.Length == 0)
                return PhotoSelectionResult.Failure(PhotoFileValidator.UnreadableOrEmptyMessage);

            if (!IsValidImageBytes(bytes, Path.GetExtension(filePath)))
                return PhotoSelectionResult.Failure(InvalidImageContentMessage);

            return PhotoSelectionResult.Success(filePath!, bytes);
        }

        private static bool IsValidImageBytes(byte[] bytes, string? extension)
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

        public static void LoadFromBytes(
            PictureBox pictureBox,
            byte[]? photoBytes,
            Action<bool>? onLoadedStateChanged = null)
        {
            LoadFromBytes(pictureBox, photoBytes, CachedDefaultAvatar, onLoadedStateChanged);
        }

        public static void LoadFromBytes(
            PictureBox pictureBox,
            byte[]? photoBytes,
            Image? fallbackImage,
            Action<bool>? onLoadedStateChanged = null)
        {
            if (pictureBox is null || pictureBox.IsDisposed)
                return;

            Image? loadedImage = BytesToBitmap(photoBytes);
            ApplyImage(pictureBox, loadedImage, fallbackImage, onLoadedStateChanged);
        }

        public static void LoadFromFile(
            PictureBox pictureBox,
            string? filePath,
            Action<bool>? onLoadedStateChanged = null)
        {
            LoadFromFile(pictureBox, filePath, CachedDefaultAvatar, onLoadedStateChanged);
        }

        public static void LoadFromFile(
            PictureBox pictureBox,
            string? filePath,
            Image? fallbackImage,
            Action<bool>? onLoadedStateChanged = null)
        {
            if (pictureBox is null || pictureBox.IsDisposed)
                return;

            byte[]? fileBytes = TryReadFileBytes(filePath);
            Image? loadedImage = BytesToBitmap(fileBytes);
            ApplyImage(pictureBox, loadedImage, fallbackImage, onLoadedStateChanged);
        }

        public static void Clear(
            PictureBox pictureBox,
            Action<bool>? onLoadedStateChanged = null)
        {
            Clear(pictureBox, CachedDefaultAvatar, onLoadedStateChanged);
        }

        public static void Clear(
            PictureBox pictureBox,
            Image? fallbackImage,
            Action<bool>? onLoadedStateChanged = null)
        {
            if (pictureBox is null || pictureBox.IsDisposed)
                return;

            ApplyImage(pictureBox, null, fallbackImage, onLoadedStateChanged);
        }

        private static void ApplyImage(
            PictureBox pictureBox,
            Image? loadedImage,
            Image? fallbackImage,
            Action<bool>? onLoadedStateChanged)
        {
            Image? oldImage = pictureBox.Image;
            pictureBox.ImageLocation = null;
            pictureBox.Image = loadedImage ?? fallbackImage;

            if (oldImage != null &&
                !ReferenceEquals(oldImage, fallbackImage) &&
                !ReferenceEquals(oldImage, CachedDefaultAvatar))
            {
                oldImage.Dispose();
            }

            onLoadedStateChanged?.Invoke(loadedImage != null);
        }

        private static byte[]? TryReadFileBytes(string? filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                return null;

            try
            {
                return File.ReadAllBytes(filePath);
            }
            catch
            {
                return null;
            }
        }

        private static Bitmap? BytesToBitmap(byte[]? bytes)
        {
            if (bytes is null || bytes.Length == 0)
                return null;

            try
            {
                using var ms = new MemoryStream(bytes);
                using var temp = new Bitmap(ms);

                const int maxDisplayDim = 512;
                if (temp.Width <= maxDisplayDim && temp.Height <= maxDisplayDim)
                    return new Bitmap(temp); // Copy so MemoryStream can close safely

                float scale = Math.Min((float)maxDisplayDim / temp.Width, (float)maxDisplayDim / temp.Height);
                int targetWidth = Math.Max(1, (int)Math.Round(temp.Width * scale));
                int targetHeight = Math.Max(1, (int)Math.Round(temp.Height * scale));

                var resized = new Bitmap(targetWidth, targetHeight);
                using var g = Graphics.FromImage(resized);
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                g.DrawImage(temp, 0, 0, targetWidth, targetHeight);
                return resized;
            }
            catch
            {
                return null;
            }
        }
    }
}

