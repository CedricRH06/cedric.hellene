using ProjectSetup.Shared.Modules.Common.Domain.Models.Base;

namespace ProjectSetup.Shared.Modules.FileManagement.Domain.Models
{
    public class FileAssociation : GuidEntity
    {
        public Guid FileMetadataId { get; set; }

        public string EntityType { get; set; } = string.Empty;

        public Guid EntityId { get; set; }

        public FileMetadata? FileMetadata { get; set; }
    }
}

//connects that file to records in other modules.