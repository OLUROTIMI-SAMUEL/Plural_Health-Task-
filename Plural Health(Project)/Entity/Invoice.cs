using Plural_Health_Project_.Helpers;

namespace Plural_Health_Project_.Entity
{
    public class Invoice
    {

        public int Id { get; set; }
        public int AppointmentId { get; set; }

        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal NetAmount { get; set; }

        public InvoiceStatus Status { get; set; } = InvoiceStatus.Unpaid;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Appointment Appointment { get; set; } = null!;
        public ICollection<InvoiceItem> Items { get; set; } = new List<InvoiceItem>();
        public Payment? Payment { get; set; }

    }
}
