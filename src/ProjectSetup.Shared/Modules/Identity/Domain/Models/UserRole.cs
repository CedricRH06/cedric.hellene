
using ProjectSetup.Shared.Modules.Common.Domain.Models.Base;

namespace ProjectSetup.Shared.Modules.Identity.Domain.Models
{
    /// <summary>
    /// Junction entity connecting users and roles.
    /// </summary>
    public class UserRole : GuidEntity
    {
        public Guid UserId { get; set; }

        public User User { get; set; } = null!;

        public Guid RoleId { get; set; }

        public Role Role { get; set; } = null!;

        public DateTime AssignedDate { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;
    }
}
