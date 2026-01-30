namespace Plural_Health_Project_.Helpers
{
    public enum AppointmentStatus
    {

        Scheduled = 1,
        AwaitingVitals = 2,
        Completed = 3,
        Cancelled = 4

    }

    public enum InvoiceStatus
    {
        Unpaid = 1,
        Paid = 2,
        Cancelled = 3
    }

    public enum WalletTransactionType
    {
        Credit = 1,
        Debit = 2
    }


}
