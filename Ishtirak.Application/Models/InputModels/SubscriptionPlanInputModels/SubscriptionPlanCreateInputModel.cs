
using System.ComponentModel.DataAnnotations;

namespace Ishtirak.Application.Models.InputModels.SubscriptionPlanInputModels
{
    public class SubscriptionPlanCreateInputModel
    {
        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int Amperage { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999.99")]
        public decimal MonthlyPrice { get; set; }

        [Required]
        [RegularExpression(
            "^[A-Z]{3}$",
            ErrorMessage = "Currency must be a three-letter uppercase code.")]
        public string Currency { get; set; } = "USD";

        public bool IsActive { get; set; } = true;

        [StringLength(500)]
        public string? Description { get; set; }
    }
}
