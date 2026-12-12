
using Ishtirak.Application.Models.DTOs.SubscriptionDtos;
using Ishtirak.Application.Models.InputModels.SubscriptionInputModels;

namespace Ishtirak.Application.Services.SubscriptionServices
{
    public interface ISubscriptionService
    {
        Task<SubscriptionDto> CreateAsync(
            SubscriptionCreateInputModel model,
            CancellationToken cancellationToken);

        Task<List<SubscriptionDto>> GetAllAsync(
            CancellationToken cancellationToken);

        Task<SubscriptionDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken);

        Task<bool> UpdateAsync(
            long id,
            SubscriptionUpdateInputModel model,
            CancellationToken cancellationToken);

        Task<bool> DeleteAsync(
            long id,
            CancellationToken cancellationToken);
    }
}
