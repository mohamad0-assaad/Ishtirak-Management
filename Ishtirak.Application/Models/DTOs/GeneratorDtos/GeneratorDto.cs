
namespace Ishtirak.Application.Models.DTOs.GeneratorDtos
{
    public class GeneratorDto
    {
        public long ID { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public decimal CapacityKVA { get; set; }

        public bool IsActive { get; set; }

        public string? Description { get; set; }

        public DateTimeOffset CreatedAt { get; set; }
    }
}
