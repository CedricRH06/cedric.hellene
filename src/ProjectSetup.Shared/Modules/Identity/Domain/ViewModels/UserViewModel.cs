
using Newtonsoft.Json;

namespace ProjectSetup.Shared.Modules.Identity.Domain.ViewModels
{
    public class UserViewModel
    {
        [JsonProperty(Order = 0)]
        public Guid Id { get; set; }

        [JsonProperty(Order = 1)]
        public string Email { get; set; } = string.Empty;

        [JsonProperty(Order = 2)]
        public string Name { get; set; } = string.Empty;

        [JsonProperty(Order = 3)]
        public bool Disabled { get; set; }

        [JsonProperty(Order = 4)]
        public string? ProfilePictureUrl { get; set; }

        [JsonProperty(Order = 5)]
        public DateTime CreatedDate { get; set; }

        [JsonProperty(Order = 6)]
        public DateTime? ModifiedDate { get; set; }

        [JsonProperty(Order = 7)]
        public DateTime? LastLogin { get; set; }
    }
}
