namespace Plural_Health_Project_.Entity
{
    public class Payment
    {

        //public int Id { get; set; }
        //public int InvoiceId { get; set; }
        //public string PaymentMethod { get; set; } = "Wallet";
        //public decimal Amount { get; set; }
        //public string Status { get; set; } = "Completed"; // Completed, Failed
        //public string TransactionReference { get; set; } = string.Empty;
        //public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        //// Navigation properties
        //public  Invoice Invoice { get; set; } = null!;

        public int Id { get; set; }
        public int InvoiceId { get; set; }

        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = "Wallet";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Invoice Invoice { get; set; } = null!;

    }
}
