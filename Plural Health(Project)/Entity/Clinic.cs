namespace Plural_Health_Project_.Entity
{
    public class Clinic
    {

        public int Id { get; set; }
        public int FacilityId { get; set; }
        public string Name { get; set; } = null!;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Facility Facility { get; set; } = null!;
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();


    }
}
