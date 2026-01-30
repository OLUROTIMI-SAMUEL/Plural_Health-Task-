namespace Plural_Health_Project_.Entity
{
    public class Patient
    {

        public int Id { get; set; }
        public int FacilityId { get; set; }

        public string PatientCode { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string? Email { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Facility Facility { get; set; } = null!;
        public Wallet Wallet { get; set; } = null!;
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();


    }
}
