
using Microsoft.AspNetCore.Http;
using ProjectSetup.Shared.Modules.Common.Data.Factory.Interfaces;
using ProjectSetup.Shared.Modules.FileManagement.Domain.Models;
using ProjectSetup.Shared.Modules.FileManagement.Domain.ViewModels;
using ProjectSetup.Shared.Modules.FileManagement.Services.Storage;

namespace ProjectSetup.Shared.Modules.FileManagement.Services
{
    public class FileManagementService : IFileManagementService
    {
        private readonly IGuidRepoFactory<FileMetadata> _fileRepoFactory;
        private readonly IGuidRepoFactory<FileAssociation> _associationRepoFactory;
        private readonly IFileStorageService _fileStorage;

        public FileManagementService(
            IGuidRepoFactory<FileMetadata> fileRepoFactory,
            IGuidRepoFactory<FileAssociation> associationRepoFactory,
            IFileStorageService fileStorage)
        {
            _fileRepoFactory = fileRepoFactory;
            _associationRepoFactory = associationRepoFactory;
            _fileStorage = fileStorage;
        }

        // Upload a physical file and save its metadata.
        public async Task<FileMetadataViewModel> UploadAsync(
            IFormFile file,
            Guid? uploadedBy = null,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(file);

            if (file.Length <= 0)
                throw new ArgumentException("The uploaded file is empty.");

            var fileRepo = _fileRepoFactory.GetRepo();

            string originalFileName = Path.GetFileName(file.FileName);

            string storageKey;

            await using (var stream = file.OpenReadStream())
            {
                storageKey = await _fileStorage.SaveAsync(
                    stream,
                    cancellationToken);
            }

            try
            {
                var metadata = new FileMetadata
                {
                    OriginalFileName = originalFileName,
                    StorageKey = storageKey,
                    ContentType = string.IsNullOrWhiteSpace(file.ContentType)
                        ? "application/octet-stream"
                        : file.ContentType,
                    Size = file.Length,
                    UploadedBy = uploadedBy
                };

                var savedFile = fileRepo.Insert(metadata);

                return MapToViewModel(savedFile);
            }
            catch
            {
                await _fileStorage.DeleteAsync(
                    storageKey,
                    CancellationToken.None);

                throw;
            }
        }

        // Attach an existing file to another application record.
        public Task<FileAssociationViewModel> AttachAsync(
            Guid fileId,
            string entityType,
            Guid entityId,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (string.IsNullOrWhiteSpace(entityType))
                throw new ArgumentException("Entity type is required.");

            if (entityId == Guid.Empty)
                throw new ArgumentException("Entity ID is required.");

            var fileRepo = _fileRepoFactory.GetRepo();
            var associationRepo = _associationRepoFactory.GetRepo();

            var file = fileRepo.Get(fileId);

            if (file == null)
                throw new KeyNotFoundException("File not found.");

            bool alreadyAttached = associationRepo
                .Where(a =>
                    a.FileMetadataId == fileId &&
                    a.EntityType == entityType.Trim() &&
                    a.EntityId == entityId)
                .Any();

            if (alreadyAttached)
                throw new InvalidOperationException(
                    "This file is already attached to this record.");

            var association = new FileAssociation
            {
                FileMetadataId = fileId,
                EntityType = entityType.Trim(),
                EntityId = entityId
            };

            var savedAssociation = associationRepo.Insert(association);

            var viewModel = new FileAssociationViewModel
            {
                Id = savedAssociation.Id,
                FileId = savedAssociation.FileMetadataId,
                EntityType = savedAssociation.EntityType,
                EntityId = savedAssociation.EntityId,
                OriginalFileName = file.OriginalFileName,
                FileUrl = $"/api/backoffice/filemanagement/file/v1/content?id={file.Id}"
            };

            return Task.FromResult(viewModel);
        }

        // Retrieve file metadata by its ID.
        public Task<FileMetadataViewModel?> GetAsync(
            Guid fileId,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var fileRepo = _fileRepoFactory.GetRepo();

            var file = fileRepo.Get(fileId);

            return Task.FromResult(
                file == null ? null : MapToViewModel(file));
        }

        // Retrieve all files attached to a particular record.
        public Task<List<FileMetadataViewModel>> GetByEntityAsync(
            string entityType,
            Guid entityId,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (string.IsNullOrWhiteSpace(entityType))
                throw new ArgumentException("Entity type is required.");

            if (entityId == Guid.Empty)
                throw new ArgumentException("Entity ID is required.");

            var associationRepo = _associationRepoFactory.GetRepo();
            var fileRepo = _fileRepoFactory.GetRepo();

            var fileIds = associationRepo
                .Where(a =>
                    a.EntityType == entityType.Trim() &&
                    a.EntityId == entityId)
                .Select(a => a.FileMetadataId)
                .ToList();

            var files = fileRepo
                .Where(f => fileIds.Contains(f.Id))
                .ToList();

            var viewModels = files
                .Select(MapToViewModel)
                .ToList();

            return Task.FromResult(viewModels);
        }

        // Open the physical file and return its metadata.
        public async Task<(Stream FileStream, FileMetadataViewModel Metadata)?> OpenReadAsync(
            Guid fileId,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var fileRepo = _fileRepoFactory.GetRepo();

            var file = fileRepo.Get(fileId);

            if (file == null)
                return null;

            var fileStream = await _fileStorage.OpenReadAsync(
                file.StorageKey,
                cancellationToken);

            if (fileStream == null)
                return null;

            return (fileStream, MapToViewModel(file));
        }

        // Remove the relationship without deleting the physical file.
        public Task RemoveAssociationAsync(
            Guid associationId,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var associationRepo = _associationRepoFactory.GetRepo();

            var association = associationRepo.Get(associationId);

            if (association == null)
                throw new KeyNotFoundException("File association not found.");

            associationRepo.Delete(association);

            return associationRepo.SaveAsync(cancellationToken);
        }

        // Delete a file only when it has no associations.
        public async Task DeleteAsync(
            Guid fileId,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var fileRepo = _fileRepoFactory.GetRepo();
            var associationRepo = _associationRepoFactory.GetRepo();

            var file = fileRepo.Get(fileId);

            if (file == null)
                throw new KeyNotFoundException("File not found.");

            bool hasAssociations = associationRepo
                .Where(a => a.FileMetadataId == fileId)
                .Any();

            if (hasAssociations)
                throw new InvalidOperationException(
                    "Cannot delete a file while it is attached to records. Remove its associations first.");

            await _fileStorage.DeleteAsync(
                file.StorageKey,
                cancellationToken);

            fileRepo.Delete(file);

            await fileRepo.SaveAsync(CancellationToken.None);
        }

        // Convert the database entity into a client-facing ViewModel.
        private static FileMetadataViewModel MapToViewModel(FileMetadata file)
        {
            return new FileMetadataViewModel
            {
                Id = file.Id,
                OriginalFileName = file.OriginalFileName,
                ContentType = file.ContentType,
                Size = file.Size,
                FileUrl = $"/api/backoffice/filemanagement/file/v1/content?id={file.Id}"
            };
        }
    }
}
