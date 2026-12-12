
using Ishtirak.Domains.Entities.Base;

namespace Ishtirak.Domains.Entities
{
    public class Generator : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public decimal CapacityKVA { get; set; }

        public bool IsActive { get; set; } = true;

        public string? Description { get; set; }
    }
}
