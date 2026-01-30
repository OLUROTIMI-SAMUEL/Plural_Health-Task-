using Microsoft.EntityFrameworkCore;
using Plural_Health_Project_.Data;
using Plural_Health_Project_.IService;

namespace Plural_Health_Project_.Service
{
    public class ClinicService : IClinicService
    {
        private readonly ApplicationDbContext _context;

        public ClinicService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<object>> GetClinicsByFacilityAsync(int facilityId)
        {
            return await _context.Clinics
                .AsNoTracking()
                .Where(c => c.FacilityId == facilityId && c.IsActive)
                .Select(c => new
                {
                    c.Id,
                    c.Name
                })
                .ToListAsync();
        }

    }
}
