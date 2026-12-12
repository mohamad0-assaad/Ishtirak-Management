
using Ishtirak.Domains.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace Ishtirak.MSSQL.Data
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(
            DbContextOptions<MyDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }

        public DbSet<Customer> Customers { get; set; } = null!;

        public DbSet<Generator> Generators { get; set; }= null!;

        public DbSet<SubscriptionPlan> SubscriptionPlans{ get; set; } = null!;


        public DbSet<Subscription> Subscriptions{ get; set; } = null!;

        public DbSet<Invoice> Invoices{ get; set; } = null!;


        public DbSet<Payment> Payments
        { get; set; } = null!;



        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(x => x.ID);

                entity.Property(x => x.Name)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(x => x.PhoneNumber)
                    .IsRequired()
                    .HasMaxLength(30);

                entity.Property(x => x.Address)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(x => x.Email)
                    .HasMaxLength(150);

                entity.Property(x => x.Notes)
                    .HasMaxLength(500);
            });


            modelBuilder.Entity<Generator>(entity =>
            {
                entity.HasKey(x => x.ID);

                entity.Property(x => x.Name)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(x => x.Location)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(x => x.CapacityKVA)
                    .HasPrecision(10, 2)
                    .IsRequired();

                entity.Property(x => x.IsActive)
                    .HasDefaultValue(true);

                entity.Property(x => x.Description)
                    .HasMaxLength(500);
            });


            modelBuilder.Entity<Subscription>(entity =>
            {
                entity.HasKey(x => x.ID);

                entity.HasOne(x => x.Customer)
                    .WithMany()
                    .HasForeignKey(x => x.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Generator)
                    .WithMany()
                    .HasForeignKey(x => x.GeneratorId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.SubscriptionPlan)
                    .WithMany()
                    .HasForeignKey(x => x.SubscriptionPlanId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(x => x.StartDate)
                    .IsRequired();

                entity.Property(x => x.MonthlyPrice)
                    .HasPrecision(18, 2)
                    .IsRequired();

                entity.Property(x => x.Currency)
                    .IsRequired()
                    .HasMaxLength(3);

                entity.Property(x => x.IsActive)
                    .HasDefaultValue(true);

                entity.Property(x => x.Notes)
                    .HasMaxLength(500);

                entity.HasIndex(x => x.CustomerId);
                entity.HasIndex(x => x.GeneratorId);
                entity.HasIndex(x => x.SubscriptionPlanId);

                entity.ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_Subscriptions_MonthlyPrice",
                        "[MonthlyPrice] >= 0");

                    t.HasCheckConstraint(
                        "CK_Subscriptions_Dates",
                        "[EndDate] IS NULL OR [EndDate] >= [StartDate]");
                });
            });




            modelBuilder.Entity<SubscriptionPlan>(entity =>
            {
                entity.HasKey(x => x.ID);

                entity.Property(x => x.Name)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(x => x.Amperage)
                    .IsRequired();

                entity.Property(x => x.MonthlyPrice)
                    .HasPrecision(18, 2)
                    .IsRequired();

                entity.Property(x => x.Currency)
                    .IsRequired()
                    .HasMaxLength(3);

                entity.Property(x => x.IsActive)
                    .HasDefaultValue(true);

                entity.Property(x => x.Description)
                    .HasMaxLength(500);

                entity.ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_SubscriptionPlans_Amperage",
                        "[Amperage] > 0");

                    t.HasCheckConstraint(
                        "CK_SubscriptionPlans_MonthlyPrice",
                        "[MonthlyPrice] >= 0");
                });
            });




            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(x => x.ID);

                entity.HasOne(x => x.Invoice)
                    .WithMany()
                    .HasForeignKey(x => x.InvoiceId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(x => x.Amount)
                    .HasPrecision(18, 2)
                    .IsRequired();

                entity.Property(x => x.PaymentDate)
                    .IsRequired();

                entity.Property(x => x.PaymentMethod)
                    .IsRequired()
                    .HasMaxLength(30);

                entity.Property(x => x.ReferenceNumber)
                    .HasMaxLength(100);

                entity.Property(x => x.Notes)
                    .HasMaxLength(500);

                entity.HasIndex(x => x.InvoiceId);

                entity.ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_Payments_Amount",
                        "[Amount] > 0");

                    t.HasCheckConstraint(
                        "CK_Payments_Method",
                        "[PaymentMethod] IN ('Cash', 'BankTransfer', 'Card')");
                });
            });





            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasIndex(e => e.Email)
                    .IsUnique();

                entity.Property(e => e.Password)
                    .IsRequired();

                entity.HasMany(e => e.UserRoles)
                    .WithOne(ur => ur.User)
                    .HasForeignKey(ur => ur.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });



            modelBuilder.Entity<Invoice>(entity =>
            {
                entity.HasKey(x => x.ID);

                entity.HasOne(x => x.Subscription)
                    .WithMany()
                    .HasForeignKey(x => x.SubscriptionId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(x => x.InvoiceNumber)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.HasIndex(x => x.InvoiceNumber)
                    .IsUnique();

                entity.HasIndex(x => new
                {
                    x.SubscriptionId,
                    x.BillingYear,
                    x.BillingMonth
                }).IsUnique();

                entity.Property(x => x.Amount)
                    .HasPrecision(18, 2)
                    .IsRequired();

                entity.Property(x => x.PaidAmount)
                    .HasPrecision(18, 2)
                    .HasDefaultValue(0);

                entity.Property(x => x.Currency)
                    .IsRequired()
                    .HasMaxLength(3);

                entity.Property(x => x.Status)
                    .IsRequired()
                    .HasMaxLength(20)
                    .HasDefaultValue("Unpaid");

                entity.Property(x => x.Notes)
                    .HasMaxLength(500);

                entity.Property(x => x.IssueDate)
                    .IsRequired();

                entity.Property(x => x.DueDate)
                    .IsRequired();

                entity.ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_Invoices_BillingMonth",
                        "[BillingMonth] BETWEEN 1 AND 12");

                    t.HasCheckConstraint(
                        "CK_Invoices_BillingYear",
                        "[BillingYear] BETWEEN 2000 AND 9999");

                    t.HasCheckConstraint(
                        "CK_Invoices_Amount",
                        "[Amount] >= 0");

                    t.HasCheckConstraint(
                        "CK_Invoices_PaidAmount",
                        "[PaidAmount] >= 0 AND [PaidAmount] <= [Amount]");

                    t.HasCheckConstraint(
                        "CK_Invoices_Dates",
                        "[DueDate] >= [IssueDate]");

                    t.HasCheckConstraint(
                        "CK_Invoices_Status",
                        "[Status] IN ('Unpaid', 'PartiallyPaid', 'Paid')");
                });
            });



            modelBuilder.Entity<Role>(entity =>
            {
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasIndex(e => e.Name)
                    .IsUnique();
            });

            modelBuilder.Entity<UserRole>(entity =>
            {
                entity.HasIndex(e => new
                {
                    e.UserId,
                    e.RoleId
                }).IsUnique();

                entity.HasOne(ur => ur.User)
                    .WithMany(u => u.UserRoles)
                    .HasForeignKey(ur => ur.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ur => ur.Role)
                    .WithMany(r => r.UserRoles)
                    .HasForeignKey(ur => ur.RoleId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
