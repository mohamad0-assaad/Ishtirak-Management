
using Ishtirak.Application.Models.DTOs.InvoiceDtos;
using Ishtirak.Application.Models.InputModels.InvoiceInputModels;

namespace Ishtirak.Application.Services.InvoiceServices
{
    public interface IInvoiceService
    {
        Task<InvoiceDto> CreateAsync(
            InvoiceCreateInputModel model,
            CancellationToken cancellationToken);

        Task<List<InvoiceDto>> GetAllAsync(
            CancellationToken cancellationToken);

        Task<InvoiceDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken);

        Task<bool> UpdateAsync(
            long id,
            InvoiceUpdateInputModel model,
            CancellationToken cancellationToken);

        Task<bool> DeleteAsync(
            long id,
            CancellationToken cancellationToken);
    }
}
