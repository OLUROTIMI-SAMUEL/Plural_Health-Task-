namespace Plural_Health_Project_.IService
{
    public interface IClinicService
    {
        Task<IEnumerable<object>> GetClinicsByFacilityAsync(int facilityId);

    }
}
