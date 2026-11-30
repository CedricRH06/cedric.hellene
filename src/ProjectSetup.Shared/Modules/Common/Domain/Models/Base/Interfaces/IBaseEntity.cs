namespace ProjectSetup.Shared.Modules.Common.Domain.Models.Base.Interfaces
{
    public interface IBaseEntity
    {
        DateTime CreatedDate { get; set; }
        DateTime? ModifiedDate { get; set; }
    }
}
