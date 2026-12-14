
namespace ProjectSetup.Shared.Modules.Identity.Domain.ViewModels
{
    public class RoleViewModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }

    public class UserRoleAssignmentResult
    {
        public int AssignedCount { get; set; }
        public int ReactivatedCount { get; set; }
        public int AlreadyActiveCount { get; set; }
        public int DeactivatedCount { get; set; }
    }
}
