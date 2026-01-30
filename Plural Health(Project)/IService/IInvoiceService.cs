using Plural_Health_Project_.DTO;

namespace Plural_Health_Project_.IService
{
    public interface IInvoiceService
    {

        Task<object> CreateInvoiceAsync(CreateInvoiceDto dto);
        Task<object> PayInvoiceAsync(PayInvoiceDto dto);

        Task<object> GetInvoiceByAppointmentAsync(int appointmentId);

    }
}
