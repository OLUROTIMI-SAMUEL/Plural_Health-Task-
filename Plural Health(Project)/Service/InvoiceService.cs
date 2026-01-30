using Microsoft.EntityFrameworkCore;
using Plural_Health_Project_.Data;
using Plural_Health_Project_.DTO;
using Plural_Health_Project_.Entity;
using Plural_Health_Project_.Helpers;
using Plural_Health_Project_.IService;

namespace Plural_Health_Project_.Service
{
    public class InvoiceService : IInvoiceService
    {

        private readonly ApplicationDbContext _context;
        private readonly ILogger<InvoiceService> _logger;

        public InvoiceService(
            ApplicationDbContext context,
            ILogger<InvoiceService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<object> CreateInvoiceAsync(CreateInvoiceDto dto)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Invoice)
                .FirstOrDefaultAsync(a => a.Id == dto.AppointmentId);

            if (appointment == null)
                throw new KeyNotFoundException("Appointment not found.");

            if (appointment.Invoice != null)
                throw new InvalidOperationException("Invoice already exists for this appointment.");

            if (dto.Items == null || !dto.Items.Any())
                throw new ArgumentException("Invoice must contain at least one item.");

            decimal totalAmount = 0;
            var invoiceItems = new List<InvoiceItem>();

            foreach (var item in dto.Items)
            {
                if (item.Quantity <= 0 || item.UnitPrice <= 0)
                    throw new ArgumentException("Invalid quantity or unit price.");

                var lineTotal = item.Quantity * item.UnitPrice;
                totalAmount += lineTotal;

                invoiceItems.Add(new InvoiceItem
                {
                    ServiceName = item.ServiceName,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    LineTotal = lineTotal
                });
            }

            if (dto.DiscountAmount < 0 || dto.DiscountAmount > totalAmount)
                throw new ArgumentException("Invalid discount amount.");

            var invoice = new Invoice
            {
                AppointmentId = appointment.Id,
                TotalAmount = totalAmount,
                DiscountAmount = dto.DiscountAmount,
                NetAmount = totalAmount - dto.DiscountAmount,
                Status = InvoiceStatus.Unpaid,
                Items = invoiceItems
            };

            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Invoice {InvoiceId} created for Appointment {AppointmentId}",
                invoice.Id, appointment.Id);

            return new
            {
                invoice.Id,
                invoice.TotalAmount,
                invoice.DiscountAmount,
                invoice.NetAmount,
                invoice.Status
            };
        }

        public async Task<object> PayInvoiceAsync(PayInvoiceDto dto)
        {
            var invoice = await _context.Invoices
                .Include(i => i.Appointment)
                    .ThenInclude(a => a.Patient)
                        .ThenInclude(p => p.Wallet)
                .FirstOrDefaultAsync(i => i.Id == dto.InvoiceId);

            if (invoice == null)
                throw new KeyNotFoundException("Invoice not found.");

            if (invoice.Status == InvoiceStatus.Paid)
                throw new InvalidOperationException("Invoice already paid.");

            var wallet = invoice.Appointment.Patient.Wallet;

            if (wallet == null)
                throw new InvalidOperationException("Patient wallet not found.");

            if (wallet.Balance < invoice.NetAmount)
                throw new InvalidOperationException("Insufficient wallet balance.");

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                wallet.Balance -= invoice.NetAmount;
                wallet.UpdatedAt = DateTime.UtcNow;

                _context.WalletTransactions.Add(new WalletTransaction
                {
                    WalletId = wallet.Id,
                    TransactionType = WalletTransactionType.Debit,
                    Amount = invoice.NetAmount,
                    Reference = $"INV-{invoice.Id}",
                    Description = "Invoice payment"
                });

                _context.Payments.Add(new Payment
                {
                    InvoiceId = invoice.Id,
                    Amount = invoice.NetAmount,
                    PaymentMethod = "Wallet"
                });

                invoice.Status = InvoiceStatus.Paid;
                invoice.Appointment.Status = AppointmentStatus.AwaitingVitals;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new
                {
                    invoice.Id,
                    invoice.Status,
                    walletBalance = wallet.Balance,
                    appointmentStatus = invoice.Appointment.Status.ToString()
                };
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<object> GetInvoiceByAppointmentAsync(int appointmentId)
        {
            var invoice = await _context.Invoices
                .Include(i => i.Items)
                .FirstOrDefaultAsync(i => i.AppointmentId == appointmentId);

            if (invoice == null)
                return null;

            return new
            {
                invoice.Id,
                invoice.TotalAmount,
                invoice.DiscountAmount,
                invoice.NetAmount,
                Status = invoice.Status.ToString(),
                Items = invoice.Items.Select(i => new
                {
                    i.ServiceName,
                    i.Quantity,
                    i.UnitPrice,
                    i.LineTotal
                })
            };
        }


    }
}
