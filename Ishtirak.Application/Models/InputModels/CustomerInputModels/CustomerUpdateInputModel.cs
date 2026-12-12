
using System.ComponentModel.DataAnnotations;

namespace Ishtirak.Application.Models.InputModels.CustomerInputModels
{
    public class CustomerUpdateInputModel
    {
        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(250)]
        public string Address { get; set; } = string.Empty;

        [EmailAddress]
        [StringLength(150)]
        public string? Email { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }
    }
}
