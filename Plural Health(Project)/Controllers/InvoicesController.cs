using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Plural_Health_Project_.Data;
using Plural_Health_Project_.DTO;
using Plural_Health_Project_.Entity;
using Plural_Health_Project_.Helpers;
using Plural_Health_Project_.IService;

namespace Plural_Health_Project_.Controllers
{
    [ApiController]
    [Route("api/invoices")]
    public class InvoicesController : ControllerBase
    {

        private readonly IInvoiceService _invoiceService;

        public InvoicesController(IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateInvoice(CreateInvoiceDto dto)
        {
            try
            {
                var result = await _invoiceService.CreateInvoiceAsync(dto);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("pay")]
        public async Task<IActionResult> PayInvoice(PayInvoiceDto dto)
        {
            try
            {
                var result = await _invoiceService.PayInvoiceAsync(dto);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("by-appointment/{appointmentId}")]
        public async Task<IActionResult> GetInvoiceByAppointment(int appointmentId)
        {
            var result = await _invoiceService.GetInvoiceByAppointmentAsync(appointmentId);

            if (result == null)
                return NotFound("Invoice not found.");

            return Ok(result);
        }
    }
}
