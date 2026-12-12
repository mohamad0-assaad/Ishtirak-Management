
using System.ComponentModel.DataAnnotations;

namespace Ishtirak.Application.Models.InputModels.InvoiceInputModels
{
    public class InvoiceCreateInputModel
    {
        [Range(1, long.MaxValue)]
        public long SubscriptionId { get; set; }

        [Range(2000, 9999)]
        public int BillingYear { get; set; }

        [Range(1, 12)]
        public int BillingMonth { get; set; }

        [Required]
        public DateTime IssueDate { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }
    }
}
