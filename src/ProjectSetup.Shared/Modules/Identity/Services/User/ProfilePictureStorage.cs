using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace ProjectSetup.Shared.Modules.Identity.Services.User
{
    public interface IProfilePictureStorage
    {
        string? BuildUrl(Guid userId, string? fileName);
        Task<string> SaveAsync(Guid userId, IFormFile file, string? previousFileName, CancellationToken ct = default);
        (string FilePath, string ContentType)? ResolveFile(string? fileName);
    }

    public class ProfilePictureStorage(
        IHostEnvironment env,
        IConfiguration configuration,
        IHttpContextAccessor httpContextAccessor) : IProfilePictureStorage
    {
        private const long MaxFileSizeBytes = 5 * 1024 * 1024;

        private static readonly Dictionary<string, string> ExtensionToContentType = new(StringComparer.OrdinalIgnoreCase)
        {
            [".jpg"] = "image/jpeg",
            [".jpeg"] = "image/jpeg",
            [".png"] = "image/png",
            [".webp"] = "image/webp"
        };

        private readonly string storageDirectory = ResolveStorageDirectory(env, configuration);

        public string? BuildUrl(Guid userId, string? fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return null;

            var request = httpContextAccessor.HttpContext?.Request;
            var surface = request?.Path.StartsWithSegments("/api/backoffice", StringComparison.OrdinalIgnoreCase) == true
                ? "backoffice"
                : "app";

            var relativeUrl = $"{request?.PathBase}/api/{surface}/identity/user/v1/profile-picture?id={userId}";

            if (request is not null && request.Host.HasValue)
                return $"{request.Scheme}://{request.Host}{relativeUrl}";

            return relativeUrl;
        }

        public async Task<string> SaveAsync(
            Guid userId,
            IFormFile file,
            string? previousFileName,
            CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(file);

            if (file.Length == 0)
                throw new ArgumentException("Profile picture file cannot be empty.");

            if (file.Length > MaxFileSizeBytes)
                throw new ArgumentException("Profile picture exceeds the 5 MB size limit.");

            var ext = Path.GetExtension(file.FileName);
            if (string.IsNullOrWhiteSpace(ext) || !ExtensionToContentType.TryGetValue(ext, out var expectedContentType))
                throw new ArgumentException("Only .jpg, .jpeg, .png, and .webp images are allowed.");

            if (!string.Equals(file.ContentType, expectedContentType, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException($"Invalid content type '{file.ContentType}'. Expected '{expectedContentType}'.");

            Directory.CreateDirectory(storageDirectory);

            var newFileName = $"{userId:D}_{Guid.NewGuid():N}{ext.ToLowerInvariant()}";
            var destinationPath = Path.Combine(storageDirectory, newFileName);

            await using (var stream = new FileStream(destinationPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                await file.CopyToAsync(stream, ct);
            }

            DeleteIfExists(previousFileName);

            return newFileName;
        }

        public (string FilePath, string ContentType)? ResolveFile(string? fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return null;

            var safeName = Path.GetFileName(fileName);
            var ext = Path.GetExtension(safeName);
            if (!ExtensionToContentType.TryGetValue(ext, out var contentType))
                return null;

            var fullPath = Path.Combine(storageDirectory, safeName);
            return File.Exists(fullPath) ? (fullPath, contentType) : null;
        }

        private void DeleteIfExists(string? fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return;

            var safeName = Path.GetFileName(fileName);
            var fullPath = Path.Combine(storageDirectory, safeName);
            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }

        private static string ResolveStorageDirectory(IHostEnvironment env, IConfiguration configuration)
        {
            var configured = configuration["FileStorage:ProfilePicturesPath"];
            var path = string.IsNullOrWhiteSpace(configured)
                ? Path.Combine("uploads", "profile-pictures")
                : configured;

            return Path.GetFullPath(Path.Combine(env.ContentRootPath, path));
        }
    }
}

