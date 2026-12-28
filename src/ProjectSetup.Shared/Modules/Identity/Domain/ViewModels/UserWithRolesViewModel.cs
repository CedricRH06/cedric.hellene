
using Newtonsoft.Json;

namespace ProjectSetup.Shared.Modules.Identity.Domain.ViewModels
{
    public class UserWithRolesViewModel : UserViewModel
    {
        [JsonProperty(Order = 8)]
        public List<RoleSummaryViewModel> Roles { get; set; }
            = new List<RoleSummaryViewModel>();
    }
}
