
using System.ComponentModel.DataAnnotations;

namespace Ishtirak.Application.Models.InputModels.PaymentInputModels
{
    public class PaymentCreateInputModel
    {
        [Range(1, long.MaxValue)]
        public long InvoiceId { get; set; }

        [Range(
            typeof(decimal),
            "0.01",
            "9999999999999999.99",
            ErrorMessage = "Payment amount must be greater than zero.")]
        public decimal Amount { get; set; }

        [Required]
        public DateTime PaymentDate { get; set; }

        [Required]
        [RegularExpression(
            "^(Cash|BankTransfer|Card)$",
            ErrorMessage = "Payment method must be Cash, BankTransfer, or Card.")]
        public string PaymentMethod { get; set; } = "Cash";

        [StringLength(100)]
        public string? ReferenceNumber { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }
    }
}
