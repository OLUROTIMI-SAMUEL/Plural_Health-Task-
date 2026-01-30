namespace Plural_Health_Project_.Entity
{
    public class Wallet
    {

        public int Id { get; set; }
        public int PatientId { get; set; }

        public decimal Balance { get; set; }
        public string Currency { get; set; } = "NGN";
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public Patient Patient { get; set; } = null!;
        public ICollection<WalletTransaction> Transactions { get; set; } = new List<WalletTransaction>();

    }
}
