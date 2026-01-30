namespace Plural_Health_Project_.DTO
{
    public class AppointmentRecordDto
    {

        public int AppointmentId { get; set; }
        public string PatientName { get; set; } = null!;
        public string PatientCode { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public DateOnly AppointmentDate { get; set; }
        public TimeOnly AppointmentTime { get; set; }
        public string Status { get; set; } = null!;
        public string ClinicName { get; set; } = null!;
        public decimal WalletBalance { get; set; }
        public string Currency { get; set; } = null!;

    }
}
