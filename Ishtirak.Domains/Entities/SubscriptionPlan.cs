
using Ishtirak.Domains.Entities.Base;

namespace Ishtirak.Domains.Entities
{
    public class SubscriptionPlan : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public int Amperage { get; set; }

        public decimal MonthlyPrice { get; set; }

        public string Currency { get; set; } = "USD";

        public bool IsActive { get; set; } = true;

        public string? Description { get; set; }
    }
}
