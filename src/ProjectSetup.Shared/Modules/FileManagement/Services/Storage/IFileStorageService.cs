
namespace ProjectSetup.Shared.Modules.FileManagement.Services.Storage
{
    public interface IFileStorageService
    {
        Task<string> SaveAsync(
            Stream fileStream,
            CancellationToken cancellationToken = default);

        Task<Stream?> OpenReadAsync(
            string storageKey,
            CancellationToken cancellationToken = default);

        Task DeleteAsync(
            string storageKey,
            CancellationToken cancellationToken = default);
    }
}
