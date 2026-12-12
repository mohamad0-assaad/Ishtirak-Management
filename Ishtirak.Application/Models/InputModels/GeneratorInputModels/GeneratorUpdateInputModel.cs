
using System.ComponentModel.DataAnnotations;

namespace Ishtirak.Application.Models.InputModels.GeneratorInputModels
{
    public class GeneratorUpdateInputModel
    {
        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(250)]
        public string Location { get; set; } = string.Empty;

        [Required]
        [Range(typeof(decimal), "0.01", "99999999.99")]
        public decimal CapacityKVA { get; set; }

        public bool IsActive { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }
    }
}
