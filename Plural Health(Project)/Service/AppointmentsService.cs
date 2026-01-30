using Microsoft.EntityFrameworkCore;
using Plural_Health_Project_.Data;
using Plural_Health_Project_.DTO;
using Plural_Health_Project_.IService;

namespace Plural_Health_Project_.Service
{
    public class AppointmentsService : IAppointmentsService
    {

        private readonly ApplicationDbContext _context;
        private readonly ILogger<AppointmentsService> _logger;

        public AppointmentsService(
            ApplicationDbContext context,
            ILogger<AppointmentsService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<PagedResultDto<AppointmentRecordDto>> GetAppointmentsAsync(
            DateOnly? fromDate,
            DateOnly? toDate,
            int? clinicId,
            string? search,
            int pageNumber,
            int pageSize)
        {
            _logger.LogInformation("Loading appointment records");

            var query = _context.Appointments
                .AsNoTracking()
                .Include(a => a.Patient)
                    .ThenInclude(p => p.Wallet)
                .Include(a => a.Clinic)
                .AsQueryable();

            // 🔹 Default date = today
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            query = query.Where(a =>
                (!fromDate.HasValue || a.AppointmentDate >= fromDate) &&
                (!toDate.HasValue || a.AppointmentDate <= toDate));

            if (!fromDate.HasValue && !toDate.HasValue)
            {
                query = query.Where(a => a.AppointmentDate == today);
            }

            // 🔹 Clinic filter
            if (clinicId.HasValue)
            {
                query = query.Where(a => a.ClinicId == clinicId);
            }

            // 🔹 Search filter
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(a =>
                    a.Patient.FirstName.Contains(search) ||
                    a.Patient.LastName.Contains(search) ||
                    a.Patient.PatientCode.Contains(search) ||
                    a.Patient.PhoneNumber.Contains(search));
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(a => a.AppointmentDate)
                .ThenBy(a => a.AppointmentTime)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(a => new AppointmentRecordDto
                {
                    AppointmentId = a.Id,
                    PatientName = $"{a.Patient.FirstName} {a.Patient.LastName}",
                    PatientCode = a.Patient.PatientCode,
                    PhoneNumber = a.Patient.PhoneNumber,
                    AppointmentDate = a.AppointmentDate,
                    AppointmentTime = a.AppointmentTime,
                    Status = a.Status.ToString(),
                    ClinicName = a.Clinic.Name,
                    WalletBalance = a.Patient.Wallet.Balance,
                    Currency = a.Patient.Wallet.Currency
                })
                .ToListAsync();

            return new PagedResultDto<AppointmentRecordDto>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount,
                Items = items
            };
        }

    }
}
