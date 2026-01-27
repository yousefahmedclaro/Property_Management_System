using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Claro.Application.Common.Enums;
using Microsoft.AspNetCore.Http;

namespace Claro.Application.Common.Helpers
{
    internal record FileContent(IEnumerable<byte> Bytes, string Extension, string ContentType)
    {
        public bool Equals(byte[] file) => file.Take(Bytes.Count()).SequenceEqual(Bytes);
    }

    public static class FileHelper
    {
        private static readonly List<FileContent> FileContents = new()
        {
            new FileContent(new byte[] { 0x42, 0x4D }, "bmp", "image/bmp"),
            new FileContent(new byte[] { 0, 0, 1, 0 }, "ico", "image/ico"),
            new FileContent(new byte[] { 0xFF, 0xD8, 0xFF }, "jpg", "image/jpg"),
            new FileContent(new byte[] { 0x89, 0x50, 0x4E, 0x47 }, "png", "image/png"),
            new FileContent(new byte[] { 0x25, 0x50, 0x44, 0x46 }, "pdf", "file/pdf")
        };

        public static bool ValidateFile(this IFormFile file, FileType fileType)
        {
            var isValid = ValidateType(fileType, Path.GetExtension(file.FileName).ToLower());

            var task = Task.Run(() =>
            {
                try
                {
                    var bytes = file.GetBytes();

                    if (bytes.Length == 0)
                    {
                        isValid = true;
                        return;
                    }

                    var type = GetFileType(bytes[..4]);

                    isValid = ValidateType(fileType, type.extension);
                }
                catch
                {
                    // ignored
                }
            });

            Task.WaitAll(task);

            return isValid;
        }

        public static bool ValidateFile(this IFormFile file, int maxSize)
        {
            var isValid = false;

            var task = Task.Run(() =>
            {
                try
                {
                    var bytes = file.GetBytes();

                    if (bytes.Length == 0)
                    {
                        isValid = true;
                        return;
                    }

                    var size = FileSize(bytes);

                    isValid = size < maxSize;
                }
                catch
                {
                    // ignored
                }
            });

            Task.WaitAll(task);

            return isValid;
        }

        public static (string extension, string contentType) GetFileType(byte[] file)
        {
            var fileContent = FileContents.FirstOrDefault(c => c.Equals(file));

            return fileContent is not null ? (fileContent.Extension, fileContent.ContentType) : (null, null);
        }

        public static byte[] GetBytes(this IFormFile formFile)
        {
            using var memoryStream = new MemoryStream();

            formFile.CopyToAsync(memoryStream);

            return memoryStream.ToArray();
        }

        private static float FileSize(IReadOnlyCollection<byte> file) => (float) file.Count / 1024 / 1024;

        private static bool ValidateType(FileType type, string extension) => type switch
        {
            FileType.Picture => extension is "jpg" or "png" or "jpeg",
            FileType.Pdf => extension == "pdf",
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
        };
    }
}
