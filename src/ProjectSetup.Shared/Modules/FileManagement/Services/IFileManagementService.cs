
using Microsoft.AspNetCore.Http;
using ProjectSetup.Shared.Modules.FileManagement.Domain.ViewModels;

namespace ProjectSetup.Shared.Modules.FileManagement.Services
{
    public interface IFileManagementService
    {
        Task<FileMetadataViewModel> UploadAsync(
            IFormFile file,
            Guid? uploadedBy = null,
            CancellationToken cancellationToken = default);

        Task<FileAssociationViewModel> AttachAsync(
            Guid fileId,
            string entityType,
            Guid entityId,
            CancellationToken cancellationToken = default);

        Task<FileMetadataViewModel?> GetAsync(
            Guid fileId,
            CancellationToken cancellationToken = default);

        Task<List<FileMetadataViewModel>> GetByEntityAsync(
            string entityType,
            Guid entityId,
            CancellationToken cancellationToken = default);

        Task<(Stream FileStream, FileMetadataViewModel Metadata)?> OpenReadAsync(
            Guid fileId,
            CancellationToken cancellationToken = default);

        Task RemoveAssociationAsync(
            Guid associationId,
            CancellationToken cancellationToken = default);

        Task DeleteAsync(
            Guid fileId,
            CancellationToken cancellationToken = default);
    }
}
