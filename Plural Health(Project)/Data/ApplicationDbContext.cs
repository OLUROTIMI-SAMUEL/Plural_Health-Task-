using Microsoft.EntityFrameworkCore;
using Plural_Health_Project_.Entity;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Plural_Health_Project_.Data
{
    public class ApplicationDbContext : DbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }


        public DbSet<Facility> Facilities => Set<Facility>();
        public DbSet<Clinic> Clinics => Set<Clinic>();
        public DbSet<Patient> Patients => Set<Patient>();
        public DbSet<Wallet> Wallets => Set<Wallet>();
        public DbSet<WalletTransaction> WalletTransactions => Set<WalletTransaction>();
        public DbSet<Appointment> Appointments => Set<Appointment>();
        public DbSet<Invoice> Invoices => Set<Invoice>();
        public DbSet<InvoiceItem> InvoiceItems => Set<InvoiceItem>();
        public DbSet<Payment> Payments => Set<Payment>();



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Wallet>()
                .Property(x => x.Balance)
                .HasPrecision(18, 2);

            modelBuilder.Entity<WalletTransaction>()
                .Property(x => x.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Invoice>()
                .Property(x => x.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Invoice>()
                .Property(x => x.DiscountAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Invoice>()
                .Property(x => x.NetAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<InvoiceItem>()
                .Property(x => x.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<InvoiceItem>()
                .Property(x => x.LineTotal)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Payment>()
                .Property(x => x.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Appointment>()
    .HasOne(a => a.Patient)
    .WithMany(p => p.Appointments)
    .HasForeignKey(a => a.PatientId)
    .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Clinic)
                .WithMany(c => c.Appointments)
                .HasForeignKey(a => a.ClinicId)
                .OnDelete(DeleteBehavior.Restrict);
        }


        //public DbSet<Facility> Facilities { get; set; }
        //public DbSet<Clinic> Clinics { get; set; }
        //public DbSet<Patient> Patients { get; set; }
        //public DbSet<Appointment> Appointments { get; set; }
        //public DbSet<Invoice> Invoices { get; set; }
        //public DbSet<InvoiceItem> InvoiceItems { get; set; }
        //public DbSet<Payment> Payments { get; set; }
        //public DbSet<User> Users { get; set; }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);

        //    // Facility Configuration
        //    modelBuilder.Entity<Facility>(entity =>
        //    {
        //        entity.HasKey(e => e.Id);
        //        entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
        //        entity.Property(e => e.Code).IsRequired().HasMaxLength(50);
        //        entity.HasIndex(e => e.Code).IsUnique();
        //    });

        //    // Clinic Configuration
        //    modelBuilder.Entity<Clinic>(entity =>
        //    {
        //        entity.HasKey(e => e.Id);
        //        entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
        //        entity.Property(e => e.Code).IsRequired().HasMaxLength(50);
        //        entity.HasIndex(e => e.Code).IsUnique();
        //        entity.HasOne(e => e.Facility)
        //            .WithMany(f => f.Clinics)
        //            .HasForeignKey(e => e.FacilityId)
        //            .OnDelete(DeleteBehavior.Restrict);
        //    });

        //    // Patient Configuration
        //    modelBuilder.Entity<Patient>(entity =>
        //    {
        //        entity.HasKey(e => e.Id);
        //        entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
        //        entity.Property(e => e.Code).IsRequired().HasMaxLength(50);
        //        entity.Property(e => e.Phone).IsRequired().HasMaxLength(20);
        //        entity.Property(e => e.Email).HasMaxLength(200);
        //        entity.Property(e => e.WalletBalance).HasColumnType("decimal(18,2)");
        //        entity.HasIndex(e => e.Code).IsUnique();
        //        entity.HasIndex(e => e.Phone);
        //    });

        //    // Appointment Configuration
        //    modelBuilder.Entity<Appointment>(entity =>
        //    {
        //        entity.HasKey(e => e.Id);
        //        entity.Property(e => e.AppointmentType).IsRequired().HasMaxLength(100);
        //        entity.Property(e => e.Status).HasConversion<int>();
        //        entity.HasOne(e => e.Patient)
        //            .WithMany(p => p.Appointments)
        //            .HasForeignKey(e => e.PatientId)
        //            .OnDelete(DeleteBehavior.Restrict);
        //        entity.HasOne(e => e.Clinic)
        //            .WithMany(c => c.Appointments)
        //            .HasForeignKey(e => e.ClinicId)
        //            .OnDelete(DeleteBehavior.Restrict);
        //        entity.HasIndex(e => e.AppointmentTime);
        //        entity.HasIndex(e => e.Status);
        //    });

        //    // Invoice Configuration
        //    modelBuilder.Entity<Invoice>(entity =>
        //    {
        //        entity.HasKey(e => e.Id);
        //        entity.Property(e => e.InvoiceNumber).IsRequired().HasMaxLength(50);
        //        entity.Property(e => e.SubTotal).HasColumnType("decimal(18,2)");
        //        entity.Property(e => e.DiscountPercentage).HasColumnType("decimal(5,2)");
        //        entity.Property(e => e.DiscountAmount).HasColumnType("decimal(18,2)");
        //        entity.Property(e => e.Total).HasColumnType("decimal(18,2)");
        //        entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
        //        entity.HasIndex(e => e.InvoiceNumber).IsUnique();
        //        entity.HasOne(e => e.Patient)
        //            .WithMany(p => p.Invoices)
        //            .HasForeignKey(e => e.PatientId)
        //            .OnDelete(DeleteBehavior.Restrict);
        //        entity.HasOne(e => e.Appointment)
        //            .WithMany(a => a.Invoices)
        //            .HasForeignKey(e => e.AppointmentId)
        //            .OnDelete(DeleteBehavior.Restrict);
        //    });

        //    // InvoiceItem Configuration
        //    modelBuilder.Entity<InvoiceItem>(entity =>
        //    {
        //        entity.HasKey(e => e.Id);
        //        entity.Property(e => e.ServiceName).IsRequired().HasMaxLength(200);
        //        entity.Property(e => e.Description).HasMaxLength(500);
        //        entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
        //        entity.Property(e => e.TotalPrice).HasColumnType("decimal(18,2)");
        //        entity.HasOne(e => e.Invoice)
        //            .WithMany(i => i.InvoiceItems)
        //            .HasForeignKey(e => e.InvoiceId)
        //            .OnDelete(DeleteBehavior.Cascade);
        //    });

        //    // Payment Configuration
        //    modelBuilder.Entity<Payment>(entity =>
        //    {
        //        entity.HasKey(e => e.Id);
        //        entity.Property(e => e.PaymentMethod).IsRequired().HasMaxLength(50);
        //        entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
        //        entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
        //        entity.Property(e => e.TransactionReference).HasMaxLength(100);
        //        entity.HasOne(e => e.Invoice)
        //            .WithMany(i => i.Payments)
        //            .HasForeignKey(e => e.InvoiceId)
        //            .OnDelete(DeleteBehavior.Restrict);
        //    });

        //    // User Configuration
        //    modelBuilder.Entity<User>(entity =>
        //    {
        //        entity.HasKey(e => e.Id);
        //        entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
        //        entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
        //        entity.Property(e => e.PasswordHash).IsRequired();
        //        entity.Property(e => e.Role).IsRequired().HasMaxLength(50);
        //        entity.HasIndex(e => e.Username).IsUnique();
        //        entity.HasIndex(e => e.Email).IsUnique();
        //        entity.HasOne(e => e.Facility)
        //            .WithMany(f => f.Users)
        //            .HasForeignKey(e => e.FacilityId)
        //            .OnDelete(DeleteBehavior.Restrict);
        //    });
        //}

    }
}
