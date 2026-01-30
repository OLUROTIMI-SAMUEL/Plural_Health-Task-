using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Plural_Health_Project_.Data;
using Plural_Health_Project_.DTO;
using Plural_Health_Project_.IService;

namespace Plural_Health_Project_.Controllers
{
    [ApiController]
    [Route("api/appointments")]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentsService _appointmentService;

        public AppointmentsController(IAppointmentsService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResultDto<AppointmentRecordDto>>> GetAppointments(
            DateOnly? fromDate,
            DateOnly? toDate,
            int? clinicId,
            string? search,
            int pageNumber = 1,
            int pageSize = 20)
        {
            var result = await _appointmentService.GetAppointmentsAsync(
                fromDate,
                toDate,
                clinicId,
                search,
                pageNumber,
                pageSize);

            return Ok(result);
        }
    }
}
