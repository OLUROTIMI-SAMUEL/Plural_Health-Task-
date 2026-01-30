using Plural_Health_Project_.Helpers;

namespace Plural_Health_Project_.Entity
{
    public class Appointment
    {

        public int Id { get; set; }
        public int FacilityId { get; set; }
        public int ClinicId { get; set; }
        public int PatientId { get; set; }

        public DateOnly AppointmentDate { get; set; }
        public TimeOnly AppointmentTime { get; set; }
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Clinic Clinic { get; set; } = null!;
        public Patient Patient { get; set; } = null!;
        public Invoice? Invoice { get; set; }

    }
}
