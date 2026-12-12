
using Ishtirak.Application.Models.DTOs.SubscriptionPlanDtos;
using Ishtirak.Application.Models.InputModels.SubscriptionPlanInputModels;

namespace Ishtirak.Application.Services.SubscriptionPlanServices
{
    public interface ISubscriptionPlanService
    {
        Task<SubscriptionPlanDto> CreateAsync(
            SubscriptionPlanCreateInputModel model,
            CancellationToken cancellationToken);

        Task<List<SubscriptionPlanDto>> GetAllAsync(
            CancellationToken cancellationToken);

        Task<SubscriptionPlanDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken);

        Task<bool> UpdateAsync(
            long id,
            SubscriptionPlanUpdateInputModel model,
            CancellationToken cancellationToken);

        Task<bool> DeleteAsync(
            long id,
            CancellationToken cancellationToken);
    }
}
