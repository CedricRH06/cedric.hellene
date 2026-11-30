using System.ComponentModel.DataAnnotations;

namespace ProjectSetup.Shared.Modules.Identity.Domain.Inputs
{
    public class UserInput
    {
        [Required, EmailAddress, MaxLength(254)] public string Email { get; set; } = string.Empty;
        [Required, MaxLength(120)] public string Name { get; set; } = string.Empty;
    }

    /// <summary>Backoffice POST create.</summary>
    public class UserCreateInput : UserInput { }

    /// <summary>Backoffice PUT update.</summary>
    public class UserUpdateInput : UserInput
    {
        public bool Disabled { get; set; }
    }
}
