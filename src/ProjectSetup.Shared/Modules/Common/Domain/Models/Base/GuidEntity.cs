using ProjectSetup.Shared.Modules.Common.Domain.Models.Base.Interfaces;

namespace ProjectSetup.Shared.Modules.Common.Domain.Models.Base
{
    public class GuidEntity : IBaseEntity
    {
        public Guid Id { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? ModifiedDate { get; set; } = DateTime.UtcNow;
    }
}
