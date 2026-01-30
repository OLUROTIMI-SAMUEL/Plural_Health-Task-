using Plural_Health_Project_.DTO;

namespace Plural_Health_Project_.IService
{
    public interface IPatientService
    {

        Task<object> CreatePatientAsync(CreatePatientDto dto);
        Task<object> ScheduleAppointmentAsync(ScheduleAppointmentDto dto);

        Task<object> GetPatientByIdAsync(int patientId);

        Task<IEnumerable<object>> GetPatientAppointmentsAsync(int patientId);

    }
}
