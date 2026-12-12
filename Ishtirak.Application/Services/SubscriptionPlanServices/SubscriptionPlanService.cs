
using Ishtirak.Application.Models.DTOs.SubscriptionPlanDtos;
using Ishtirak.Application.Models.InputModels.SubscriptionPlanInputModels;
using Ishtirak.Domains.Entities;
using Ishtirak.Domains.Repositories;

namespace Ishtirak.Application.Services.SubscriptionPlanServices
{
    public class SubscriptionPlanService : ISubscriptionPlanService
    {
        private readonly IRepository<SubscriptionPlan>
            _subscriptionPlanRepository;

        public SubscriptionPlanService(
            IRepository<SubscriptionPlan> subscriptionPlanRepository)
        {
            _subscriptionPlanRepository =
                subscriptionPlanRepository;
        }

        public async Task<SubscriptionPlanDto> CreateAsync(
            SubscriptionPlanCreateInputModel model,
            CancellationToken cancellationToken)
        {
            var plan = new SubscriptionPlan
            {
                Name = model.Name.Trim(),
                Amperage = model.Amperage,
                MonthlyPrice = model.MonthlyPrice,
                Currency = model.Currency.Trim().ToUpperInvariant(),
                IsActive = model.IsActive,
                Description = model.Description?.Trim()
            };

            await _subscriptionPlanRepository.AddAsync(
                plan, cancellationToken);

            await _subscriptionPlanRepository.SaveChangesAsync(
                cancellationToken);

            return MapToDto(plan);
        }

        public async Task<List<SubscriptionPlanDto>> GetAllAsync(
            CancellationToken cancellationToken)
        {
            var plans = await _subscriptionPlanRepository
                .GetAllAsync(cancellationToken);

            return plans
                .Select(MapToDto)
                .ToList();
        }

        public async Task<SubscriptionPlanDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken)
        {
            var plan = await _subscriptionPlanRepository
                .GetOneByFilter(
                    x => x.ID == id,
                    "",
                    cancellationToken);

            if (plan == null)
                return null;

            return MapToDto(plan);
        }

        public async Task<bool> UpdateAsync(
            long id,
            SubscriptionPlanUpdateInputModel model,
            CancellationToken cancellationToken)
        {
            var plan = await _subscriptionPlanRepository
                .GetOneByFilter(
                    x => x.ID == id,
                    "",
                    cancellationToken);

            if (plan == null)
                return false;

            plan.Name = model.Name.Trim();
            plan.Amperage = model.Amperage;
            plan.MonthlyPrice = model.MonthlyPrice;
            plan.Currency = model.Currency.Trim().ToUpperInvariant();
            plan.IsActive = model.IsActive;
            plan.Description = model.Description?.Trim();

            await _subscriptionPlanRepository.SaveChangesAsync(
                cancellationToken);

            return true;
        }

        public async Task<bool> DeleteAsync(
            long id,
            CancellationToken cancellationToken)
        {
            var plan = await _subscriptionPlanRepository
                .GetOneByFilter(
                    x => x.ID == id,
                    "",
                    cancellationToken);

            if (plan == null)
                return false;

            plan.IsDeleted = true;

            await _subscriptionPlanRepository.SaveChangesAsync(
                cancellationToken);

            return true;
        }

        private static SubscriptionPlanDto MapToDto(
            SubscriptionPlan plan)
        {
            return new SubscriptionPlanDto
            {
                ID = plan.ID,
                Name = plan.Name,
                Amperage = plan.Amperage,
                MonthlyPrice = plan.MonthlyPrice,
                Currency = plan.Currency,
                IsActive = plan.IsActive,
                Description = plan.Description,
                CreatedAt = plan.CreatedAt
            };
        }
    }
}
