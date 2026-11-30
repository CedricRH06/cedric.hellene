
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
}
