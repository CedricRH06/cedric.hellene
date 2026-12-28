
namespace ProjectSetup.Shared.Modules.FileManagement.Domain.ViewModels
{
    public class FileMetadataViewModel
    {
        public Guid Id { get; set; }

        public string OriginalFileName { get; set; } = string.Empty;

        public string ContentType { get; set; } = string.Empty;

        public long Size { get; set; }

        public string FileUrl { get; set; } = string.Empty;
    }
}
