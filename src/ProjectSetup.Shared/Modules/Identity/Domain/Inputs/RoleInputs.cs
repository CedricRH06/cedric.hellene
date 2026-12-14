
using System.ComponentModel.DataAnnotations;

namespace ProjectSetup.Shared.Modules.Identity.Domain.Inputs
{
    public class RoleInput
    {
        [Required, MaxLength(120)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }
    }

    /// <summary>BackOffice POST create.</summary>
    public class RoleCreateInput : RoleInput { }

    /// <summary>BackOffice PUT update.</summary>
    public class RoleUpdateInput : RoleInput { }

    /// <summary>BackOffice POST assign / unassign roles to users.</summary>
    public class UserRolesAssignmentInput
    {
        [Required, MinLength(1)]
        public List<Guid> UserIds { get; set; } = [];

        [Required, MinLength(1)]
        public List<Guid> RoleIds { get; set; } = [];
    }
}
