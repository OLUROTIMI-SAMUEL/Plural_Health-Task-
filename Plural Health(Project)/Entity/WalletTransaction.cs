using Plural_Health_Project_.Helpers;

namespace Plural_Health_Project_.Entity
{
    public class WalletTransaction
    {
        public int Id { get; set; }
        public int WalletId { get; set; }

        public WalletTransactionType TransactionType { get; set; }
        public decimal Amount { get; set; }
        public string Reference { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Wallet Wallet { get; set; } = null!;


    }
}
