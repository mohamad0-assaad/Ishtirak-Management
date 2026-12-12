
using Ishtirak.Application.Models.DTOs.PaymentDtos;
using Ishtirak.Application.Models.InputModels.PaymentInputModels;

namespace Ishtirak.Application.Services.PaymentServices
{
    public interface IPaymentService
    {
        Task<PaymentDto> CreateAsync(
            PaymentCreateInputModel model,
            CancellationToken cancellationToken);

        Task<List<PaymentDto>> GetAllAsync(
            CancellationToken cancellationToken);

        Task<PaymentDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken);

        Task<bool> UpdateAsync(
            long id,
            PaymentUpdateInputModel model,
            CancellationToken cancellationToken);

        Task<bool> DeleteAsync(
            long id,
            CancellationToken cancellationToken);
    }
}
