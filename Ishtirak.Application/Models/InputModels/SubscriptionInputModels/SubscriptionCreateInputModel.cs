
using System.ComponentModel.DataAnnotations;

namespace Ishtirak.Application.Models.InputModels.SubscriptionInputModels
{
    public class SubscriptionCreateInputModel
    {
        [Range(1, long.MaxValue)]
        public long CustomerId { get; set; }

        [Range(1, long.MaxValue)]
        public long GeneratorId { get; set; }

        [Range(1, long.MaxValue)]
        public long SubscriptionPlanId { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999.99")]
        public decimal MonthlyPrice { get; set; }

        [Required]
        [RegularExpression("^[A-Z]{3}$",
            ErrorMessage = "Currency must be a three-letter uppercase code.")]
        public string Currency { get; set; } = "USD";

        public bool IsActive { get; set; } = true;

        [StringLength(500)]
        public string? Notes { get; set; }
    }
}
