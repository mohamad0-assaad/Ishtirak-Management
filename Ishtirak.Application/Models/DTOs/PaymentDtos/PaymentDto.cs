
namespace Ishtirak.Application.Models.DTOs.PaymentDtos
{
    public class PaymentDto
    {
        public long ID { get; set; }

        public long InvoiceId { get; set; }

        public string InvoiceNumber { get; set; } = string.Empty;

        public long CustomerId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public string Currency { get; set; } = string.Empty;

        public DateTime PaymentDate { get; set; }

        public string PaymentMethod { get; set; } = string.Empty;

        public string? ReferenceNumber { get; set; }

        public string? Notes { get; set; }

        public decimal InvoiceAmount { get; set; }

        public decimal InvoicePaidAmount { get; set; }

        public decimal InvoiceRemainingAmount { get; set; }

        public string InvoiceStatus { get; set; } = string.Empty;

        public DateTimeOffset CreatedAt { get; set; }
    }
}
