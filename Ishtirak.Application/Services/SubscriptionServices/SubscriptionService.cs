
using Ishtirak.Application.Models.DTOs.SubscriptionDtos;
using Ishtirak.Application.Models.InputModels.SubscriptionInputModels;
using Ishtirak.Domains.Entities;
using Ishtirak.Domains.Repositories;

namespace Ishtirak.Application.Services.SubscriptionServices
{
    public class SubscriptionService : ISubscriptionService
    {
        private readonly IRepository<Subscription> _subscriptionRepository;
        private readonly IRepository<Customer> _customerRepository;
        private readonly IRepository<Generator> _generatorRepository;
        private readonly IRepository<SubscriptionPlan> _planRepository;

        private const string Includes =
            "Customer,Generator,SubscriptionPlan";

        public SubscriptionService(
            IRepository<Subscription> subscriptionRepository,
            IRepository<Customer> customerRepository,
            IRepository<Generator> generatorRepository,
            IRepository<SubscriptionPlan> planRepository)
        {
            _subscriptionRepository = subscriptionRepository;
            _customerRepository = customerRepository;
            _generatorRepository = generatorRepository;
            _planRepository = planRepository;
        }

        public async Task<SubscriptionDto> CreateAsync(
            SubscriptionCreateInputModel model,
            CancellationToken cancellationToken)
        {
            ValidateDates(model.StartDate, model.EndDate);

            await ValidateReferencesAsync(
                model.CustomerId,
                model.GeneratorId,
                model.SubscriptionPlanId,
                cancellationToken);

            var subscription = new Subscription
            {
                CustomerId = model.CustomerId,
                GeneratorId = model.GeneratorId,
                SubscriptionPlanId = model.SubscriptionPlanId,
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                MonthlyPrice = model.MonthlyPrice,
                Currency = model.Currency.Trim().ToUpperInvariant(),
                IsActive = model.IsActive,
                Notes = model.Notes?.Trim()
            };

            await _subscriptionRepository.AddAsync(
                subscription, cancellationToken);

            await _subscriptionRepository.SaveChangesAsync(
                cancellationToken);

            var saved = await _subscriptionRepository.GetOneByFilter(
                x => x.ID == subscription.ID,
                Includes,
                cancellationToken);

            return MapToDto(saved!);
        }

        public async Task<List<SubscriptionDto>> GetAllAsync(
            CancellationToken cancellationToken)
        {
            var subscriptions = await _subscriptionRepository.GetAllAsync(
                cancellationToken,
                Includes);

            return subscriptions.Select(MapToDto).ToList();
        }

        public async Task<SubscriptionDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken)
        {
            var subscription = await _subscriptionRepository.GetOneByFilter(
                x => x.ID == id,
                Includes,
                cancellationToken);

            return subscription == null
                ? null
                : MapToDto(subscription);
        }

        public async Task<bool> UpdateAsync(
            long id,
            SubscriptionUpdateInputModel model,
            CancellationToken cancellationToken)
        {
            var subscription = await _subscriptionRepository.GetOneByFilter(
                x => x.ID == id,
                "",
                cancellationToken);

            if (subscription == null)
                return false;

            ValidateDates(model.StartDate, model.EndDate);

            await ValidateReferencesAsync(
                model.CustomerId,
                model.GeneratorId,
                model.SubscriptionPlanId,
                cancellationToken);

            subscription.CustomerId = model.CustomerId;
            subscription.GeneratorId = model.GeneratorId;
            subscription.SubscriptionPlanId = model.SubscriptionPlanId;
            subscription.StartDate = model.StartDate;
            subscription.EndDate = model.EndDate;
            subscription.MonthlyPrice = model.MonthlyPrice;
            subscription.Currency = model.Currency.Trim().ToUpperInvariant();
            subscription.IsActive = model.IsActive;
            subscription.Notes = model.Notes?.Trim();

            await _subscriptionRepository.SaveChangesAsync(
                cancellationToken);

            return true;
        }

        public async Task<bool> DeleteAsync(
            long id,
            CancellationToken cancellationToken)
        {
            var subscription = await _subscriptionRepository.GetOneByFilter(
                x => x.ID == id,
                "",
                cancellationToken);

            if (subscription == null)
                return false;

            subscription.IsDeleted = true;
            subscription.IsActive = false;

            await _subscriptionRepository.SaveChangesAsync(
                cancellationToken);

            return true;
        }

        private async Task ValidateReferencesAsync(
            long customerId,
            long generatorId,
            long planId,
            CancellationToken cancellationToken)
        {
            var customer = await _customerRepository.GetOneByFilter(
                x => x.ID == customerId,
                "",
                cancellationToken);

            if (customer == null)
                throw new ArgumentException(
                    "Customer does not exist.");

            var generator = await _generatorRepository.GetOneByFilter(
                x => x.ID == generatorId,
                "",
                cancellationToken);

            if (generator == null || !generator.IsActive)
                throw new ArgumentException(
                    "Generator does not exist or is inactive.");

            var plan = await _planRepository.GetOneByFilter(
                x => x.ID == planId,
                "",
                cancellationToken);

            if (plan == null || !plan.IsActive)
                throw new ArgumentException(
                    "Subscription plan does not exist or is inactive.");
        }

        private static void ValidateDates(
            DateTime startDate,
            DateTime? endDate)
        {
            if (startDate == default)
                throw new ArgumentException(
                    "Start date is required.");

            if (endDate.HasValue && endDate.Value < startDate)
                throw new ArgumentException(
                    "End date cannot be earlier than start date.");
        }

        private static SubscriptionDto MapToDto(
            Subscription subscription)
        {
            return new SubscriptionDto
            {
                ID = subscription.ID,
                CustomerId = subscription.CustomerId,
                CustomerName = subscription.Customer.Name,
                GeneratorId = subscription.GeneratorId,
                GeneratorName = subscription.Generator.Name,
                SubscriptionPlanId = subscription.SubscriptionPlanId,
                SubscriptionPlanName = subscription.SubscriptionPlan.Name,
                Amperage = subscription.SubscriptionPlan.Amperage,
                StartDate = subscription.StartDate,
                EndDate = subscription.EndDate,
                MonthlyPrice = subscription.MonthlyPrice,
                Currency = subscription.Currency,
                IsActive = subscription.IsActive,
                Notes = subscription.Notes,
                CreatedAt = subscription.CreatedAt
            };
        }
    }
}
