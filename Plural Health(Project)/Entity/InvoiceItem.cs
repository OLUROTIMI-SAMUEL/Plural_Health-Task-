namespace Plural_Health_Project_.Entity
{
    public class InvoiceItem
    {


        public int Id { get; set; }
        public int InvoiceId { get; set; }

        public string ServiceName { get; set; } = null!;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }

        public Invoice Invoice { get; set; } = null!;

    }
}
