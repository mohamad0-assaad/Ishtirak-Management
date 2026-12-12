
using Ishtirak.Domains.Entities.Base;

namespace Ishtirak.Domains.Entities
{
    public class Invoice : BaseEntity
    {
        public long SubscriptionId { get; set; }

        public Subscription Subscription { get; set; } = null!;

        public string InvoiceNumber { get; set; } = string.Empty;

        public int BillingYear { get; set; }

        public int BillingMonth { get; set; }

        public DateTime IssueDate { get; set; }

        public DateTime DueDate { get; set; }

        public decimal Amount { get; set; }

        public string Currency { get; set; } = "USD";

        public decimal PaidAmount { get; set; } = 0;

        public string Status { get; set; } = "Unpaid";

        public string? Notes { get; set; }
    }
}
