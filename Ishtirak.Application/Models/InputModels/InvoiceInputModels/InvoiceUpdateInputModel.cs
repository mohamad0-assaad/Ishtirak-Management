
using System.ComponentModel.DataAnnotations;

namespace Ishtirak.Application.Models.InputModels.InvoiceInputModels
{
    public class InvoiceUpdateInputModel
    {
        [Required]
        public DateTime IssueDate { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }
    }
}
