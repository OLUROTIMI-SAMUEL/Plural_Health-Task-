namespace Plural_Health_Project_.DTO
{
    public class ScheduleAppointmentDto
    {

        public int FacilityId { get; set; }
        public int ClinicId { get; set; }
        public int PatientId { get; set; }
        public DateOnly AppointmentDate { get; set; }
         //public string AppointmentTime { get; set; } 

        public TimeOnly AppointmentTime { get; set; }

    }
}
