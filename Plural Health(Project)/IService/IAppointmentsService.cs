using Plural_Health_Project_.DTO;

namespace Plural_Health_Project_.IService
{
    public interface IAppointmentsService
    {
        Task<PagedResultDto<AppointmentRecordDto>> GetAppointmentsAsync(
       DateOnly? fromDate,
       DateOnly? toDate,
       int? clinicId,
       string? search,
       int pageNumber,
       int pageSize);
    }
}
