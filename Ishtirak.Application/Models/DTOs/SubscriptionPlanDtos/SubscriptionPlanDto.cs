
namespace Ishtirak.Application.Models.DTOs.SubscriptionPlanDtos
{
    public class SubscriptionPlanDto
    {
        public long ID { get; set; }

        public string Name { get; set; } = string.Empty;

        public int Amperage { get; set; }

        public decimal MonthlyPrice { get; set; }

        public string Currency { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public string? Description { get; set; }

        public DateTimeOffset CreatedAt { get; set; }
    }
}
