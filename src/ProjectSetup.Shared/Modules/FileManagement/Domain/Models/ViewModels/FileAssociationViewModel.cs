
namespace ProjectSetup.Shared.Modules.FileManagement.Domain.ViewModels
{
    public class FileAssociationViewModel
    {
        public Guid Id { get; set; }

        public Guid FileId { get; set; }

        public string EntityType { get; set; } = string.Empty;

        public Guid EntityId { get; set; }

        public string OriginalFileName { get; set; } = string.Empty;

        public string FileUrl { get; set; } = string.Empty;
    }
}
