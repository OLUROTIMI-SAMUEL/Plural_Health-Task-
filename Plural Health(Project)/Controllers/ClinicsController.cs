using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Plural_Health_Project_.IService;

namespace Plural_Health_Project_.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClinicsController : ControllerBase
    {

        private readonly IClinicService _clinicService;

        public ClinicsController(IClinicService clinicService)
        {
            _clinicService = clinicService;
        }

        [HttpGet]
        public async Task<IActionResult> GetClinics([FromQuery] int facilityId)
        {
            var result = await _clinicService.GetClinicsByFacilityAsync(facilityId);
            return Ok(result);
        }

    }
}
