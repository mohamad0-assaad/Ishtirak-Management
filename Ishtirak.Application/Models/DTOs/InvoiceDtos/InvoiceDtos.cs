
namespace Ishtirak.Application.Models.DTOs.InvoiceDtos
{
    public class InvoiceDto
    {
        public long ID { get; set; }

        public string InvoiceNumber { get; set; } = string.Empty;

        public long SubscriptionId { get; set; }

        public long CustomerId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string GeneratorName { get; set; } = string.Empty;

        public string SubscriptionPlanName { get; set; } = string.Empty;

        public int BillingYear { get; set; }

        public int BillingMonth { get; set; }

        public DateTime IssueDate { get; set; }

        public DateTime DueDate { get; set; }

        public decimal Amount { get; set; }

        public string Currency { get; set; } = string.Empty;

        public decimal PaidAmount { get; set; }

        public decimal RemainingAmount { get; set; }

        public string Status { get; set; } = string.Empty;

        public string? Notes { get; set; }

        public DateTimeOffset CreatedAt { get; set; }
    }
}
