namespace Plural_Health_Project_.DTO
{
    public class CreatePatientDto
    {

        public int FacilityId { get; set; }
        public string PatientCode { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string? Email { get; set; }

    }
}
