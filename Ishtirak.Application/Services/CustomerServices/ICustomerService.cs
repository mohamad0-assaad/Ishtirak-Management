
using Ishtirak.Application.Models.DTOs.CustomerDtos;
using Ishtirak.Application.Models.InputModels.CustomerInputModels;

namespace Ishtirak.Application.Services.CustomerServices
{
    public interface ICustomerService
    {
        Task<CustomerDto> CreateAsync(
            CustomerCreateInputModel model,
            CancellationToken cancellationToken);

        Task<List<CustomerDto>> GetAllAsync(
            CancellationToken cancellationToken);

        Task<CustomerDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken);

        Task<bool> UpdateAsync(
            long id,
            CustomerUpdateInputModel model,
            CancellationToken cancellationToken);

        Task<bool> DeleteAsync(
            long id,
            CancellationToken cancellationToken);
    }
}
