
using Ishtirak.Domains.Entities.Base;

namespace Ishtirak.Domains.Entities
{
    public class Subscription : BaseEntity
    {
        public long CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;

        public long GeneratorId { get; set; }
        public Generator Generator { get; set; } = null!;

        public long SubscriptionPlanId { get; set; }
        public SubscriptionPlan SubscriptionPlan { get; set; } = null!;

        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public decimal MonthlyPrice { get; set; }

        public string Currency { get; set; } = "USD";

        public bool IsActive { get; set; } = true;

        public string? Notes { get; set; }
    }
}
