using ProjectSetup.Shared.Modules.Common.Domain.Models.Base.Interfaces;

namespace ProjectSetup.Shared.Modules.Common.Domain.Models.Base
{
    public class DelGuidEntity : GuidEntity, IDel
    {
        public DateTime? DeletedDate { get; set; }
    }
}
