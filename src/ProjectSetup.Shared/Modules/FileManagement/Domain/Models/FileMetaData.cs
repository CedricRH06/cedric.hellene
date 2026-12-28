using ProjectSetup.Shared.Modules.Common.Domain.Models.Base;

namespace ProjectSetup.Shared.Modules.FileManagement.Domain.Models
{
    public class FileMetadata : GuidEntity
    {
        public string OriginalFileName { get; set; } = string.Empty;

        public string StorageKey { get; set; } = string.Empty;

        public string ContentType { get; set; } = string.Empty;

        public long Size { get; set; }

        public Guid? UploadedBy { get; set; }

        public ICollection<FileAssociation> Associations { get; set; }
            = new List<FileAssociation>();
    }
}

//represents the uploaded file.