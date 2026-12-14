
using ProjectSetup.Shared.Modules.Common.Domain.Models.Base;

namespace ProjectSetup.Shared.Modules.Identity.Domain.Models
{
    /// <summary>
    /// A person using the platform.
    /// </summary>
    public class User : DelGuidEntity
    {
        public string Email { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public bool Disabled { get; set; }

        public string? ProfilePicture { get; set; }

        public DateTime? LastLogin { get; set; }

        public ICollection<UserRole> UserRoles { get; set; }
            = new List<UserRole>();
    }
}
