
using System.ComponentModel.DataAnnotations;

namespace Ishtirak.Application.Models.InputModels.PaymentInputModels
{
    public class PaymentUpdateInputModel
    {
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
