namespace Plural_Health_Project_.Entity
{
    public class Facility
    {

        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Clinic> Clinics { get; set; } = new List<Clinic>();


    }
}
