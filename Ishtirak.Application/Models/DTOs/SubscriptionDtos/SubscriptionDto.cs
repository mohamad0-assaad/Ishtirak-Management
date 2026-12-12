
namespace Ishtirak.Application.Models.DTOs.SubscriptionDtos
{
    public class SubscriptionDto
    {
        public long ID { get; set; }

        public long CustomerId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public long GeneratorId { get; set; }

        public string GeneratorName { get; set; } = string.Empty;

        public long SubscriptionPlanId { get; set; }

        public string SubscriptionPlanName { get; set; } = string.Empty;

        public int Amperage { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public decimal MonthlyPrice { get; set; }

        public string Currency { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public string? Notes { get; set; }

        public DateTimeOffset CreatedAt { get; set; }
    }
}
