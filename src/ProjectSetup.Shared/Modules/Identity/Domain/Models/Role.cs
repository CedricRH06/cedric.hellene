
using ProjectSetup.Shared.Modules.Common.Domain.Models.Base;

namespace ProjectSetup.Shared.Modules.Identity.Domain.Models
{
    /// <summary>
    /// A role that can be assigned to multiple users. many to many relationship between role and users
    /// Soft-deleted through DeletedDate.
    /// </summary>
    public class Role : DelGuidEntity
    {
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public ICollection<UserRole> UserRoles { get; set; }
            = new List<UserRole>();
    }
}
