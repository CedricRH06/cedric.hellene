
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using ProjectSetup.Shared.Modules.FileManagement.Services.Options;

namespace ProjectSetup.Shared.Modules.FileManagement.Services.Storage
{
    public class LocalFileStorageService : IFileStorageService
    {
        private readonly string _rootPath;

        public LocalFileStorageService(
            IOptions<FileManagementStorageOptions> options,
            IHostEnvironment environment)
        {
            // Resolve the configured path relative to the API content root.
            _rootPath = Path.GetFullPath(
                options.Value.RootPath,
                environment.ContentRootPath);

            // Create the folder if it does not exist.
            Directory.CreateDirectory(_rootPath);
        }

        public async Task<string> SaveAsync(
            Stream fileStream,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            // Generate a unique identifier for the physical file.
            string storageKey = Guid.NewGuid().ToString("N");

            string filePath = GetFilePath(storageKey);

            try
            {
                await using var destination = new FileStream(
                    filePath,
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None,
                    81920,
                    FileOptions.Asynchronous);

                await fileStream.CopyToAsync(
                    destination,
                    cancellationToken);

                return storageKey;
            }
            catch
            {
                // Remove an incomplete file if saving fails.
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }

                throw;
            }
        }

        public Task<Stream?> OpenReadAsync(
            string storageKey,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            string filePath = GetFilePath(storageKey);

            if (!File.Exists(filePath))
            {
                return Task.FromResult<Stream?>(null);
            }

            Stream fileStream = new FileStream(
                filePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                81920,
                FileOptions.Asynchronous | FileOptions.SequentialScan);

            return Task.FromResult<Stream?>(fileStream);
        }

        public Task DeleteAsync(
            string storageKey,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            string filePath = GetFilePath(storageKey);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            return Task.CompletedTask;
        }

        private string GetFilePath(string storageKey)
        {
            // Only accept generated GUID storage keys.
            if (!Guid.TryParseExact(storageKey, "N", out _))
            {
                throw new ArgumentException(
                    "Invalid storage key.",
                    nameof(storageKey));
            }

            return Path.Combine(_rootPath, storageKey);
        }
    }
}
