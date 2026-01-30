namespace Plural_Health_Project_.DTO
{
    public class CreateInvoiceDto
    {

        public int AppointmentId { get; set; }
        public decimal DiscountAmount { get; set; } = 0;
        public List<CreateInvoiceItemDto> Items { get; set; } = new();

    }
}
