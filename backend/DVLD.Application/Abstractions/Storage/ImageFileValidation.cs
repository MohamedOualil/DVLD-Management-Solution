namespace DVLD.Application.Abstractions.Storage
{
    public static class ImageFileValidation
    {
        public const long MaxFileSizeBytes = 2 * 1024 * 1024;
        public const string PersonsFolder = "persons";

        
        public static bool TryDetectImageFormat(Stream stream, out string extension, out string contentType)
        {
            extension = string.Empty;
            contentType = string.Empty;

            if (stream is null || !stream.CanRead || !stream.CanSeek)
                return false;

            long originalPosition = stream.Position;
            stream.Position = 0;

            Span<byte> header = stackalloc byte[12];
            int totalRead = 0;
            while (totalRead < header.Length)
            {
                int bytesRead = stream.Read(header[totalRead..]);
                if (bytesRead == 0)
                    break;
                totalRead += bytesRead;
            }

            stream.Position = originalPosition;

            if (totalRead >= 8 &&
                header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47 &&
                header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A)
            {
                extension = ".png";
                contentType = "image/png";
                return true;
            }

            if (totalRead >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF)
            {
                extension = ".jpg";
                contentType = "image/jpeg";
                return true;
            }

            if (totalRead >= 12 &&
                header[0] == (byte)'R' && header[1] == (byte)'I' && header[2] == (byte)'F' && header[3] == (byte)'F' &&
                header[8] == (byte)'W' && header[9] == (byte)'E' && header[10] == (byte)'B' && header[11] == (byte)'P')
            {
                extension = ".webp";
                contentType = "image/webp";
                return true;
            }

            if (totalRead >= 2 && header[0] == (byte)'B' && header[1] == (byte)'M')
            {
                extension = ".bmp";
                contentType = "image/bmp";
                return true;
            }

            return false;
        }
    }
}
