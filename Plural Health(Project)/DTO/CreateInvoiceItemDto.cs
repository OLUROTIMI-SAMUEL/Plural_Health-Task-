namespace Plural_Health_Project_.DTO
{
    public class CreateInvoiceItemDto
    {

        public string ServiceName { get; set; } = null!;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

    }
}
