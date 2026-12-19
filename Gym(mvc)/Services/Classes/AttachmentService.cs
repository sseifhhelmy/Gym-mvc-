namespace Gym_mvc_.Services.Classes
{
    public class AttachmentService : Interfaces.IAttachmentService
    {
        private const long MaxFileSize = 5 * 1024 * 1024;
        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png"
        };

        private readonly string _storageRoot;
        private readonly ILogger<AttachmentService> _logger;

        public AttachmentService(IWebHostEnvironment environment, ILogger<AttachmentService> logger)
        {
            _storageRoot = Path.Combine(environment.ContentRootPath, "Uploads");
            _logger = logger;
        }

        public async Task<string?> UploadAsync(Stream stream, string fileName, string folderName, CancellationToken ct = default)
        {
            if (stream is null || !stream.CanRead)
            {
                _logger.LogWarning("An unreadable upload stream was rejected.");
                return null;
            }

            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
            {
                _logger.LogWarning("An upload with extension {Extension} was rejected.", extension);
                return null;
            }

            if (stream.CanSeek && (stream.Length == 0 || stream.Length > MaxFileSize))
            {
                _logger.LogWarning("An empty or oversized upload was rejected.");
                return null;
            }

            var safeFolder = Path.GetFileName(folderName);
            if (string.IsNullOrWhiteSpace(safeFolder)) return null;

            var folderPath = GetFolderPath(safeFolder);
            Directory.CreateDirectory(folderPath);
            var storedName = $"{Guid.NewGuid():N}{extension}";
            var fullPath = Path.Combine(folderPath, storedName);

            try
            {
                await using var output = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, true);
                var buffer = new byte[81920];
                long total = 0;
                int read;
                while ((read = await stream.ReadAsync(buffer.AsMemory(0, buffer.Length), ct)) > 0)
                {
                    total += read;
                    if (total > MaxFileSize)
                    {
                        await output.DisposeAsync();
                        File.Delete(fullPath);
                        _logger.LogWarning("An oversized upload was rejected while copying.");
                        return null;
                    }
                    await output.WriteAsync(buffer.AsMemory(0, read), ct);
                }

                if (total == 0)
                {
                    await output.DisposeAsync();
                    File.Delete(fullPath);
                    return null;
                }

                return storedName;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                _logger.LogError(ex, "Failed to save uploaded file.");
                if (File.Exists(fullPath)) File.Delete(fullPath);
                return null;
            }
        }

        public bool Delete(string? fileName, string folderName)
        {
            var path = GetSafeFilePath(fileName, folderName);
            if (path is null || !File.Exists(path)) return false;
            try
            {
                File.Delete(path);
                return true;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                _logger.LogError(ex, "Failed to delete attachment {FileName}.", Path.GetFileName(fileName));
                return false;
            }
        }

        public (Stream Stream, string ContentType)? GetFile(string? fileName, string folderName)
        {
            var path = GetSafeFilePath(fileName, folderName);
            if (path is null || !File.Exists(path)) return null;

            var contentType = Path.GetExtension(path).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };

            try
            {
                return (new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read), contentType);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                _logger.LogError(ex, "Failed to read attachment {FileName}.", Path.GetFileName(fileName));
                return null;
            }
        }

        private string GetFolderPath(string folderName) => Path.Combine(_storageRoot, folderName);

        private string? GetSafeFilePath(string? fileName, string folderName)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folderName)) return null;
            var safeName = Path.GetFileName(fileName);
            var safeFolder = Path.GetFileName(folderName);
            if (safeName != fileName || safeFolder != folderName) return null;
            return Path.Combine(GetFolderPath(safeFolder), safeName);
        }
    }
}
