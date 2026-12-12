
using Ishtirak.Application.Models.DTOs.GeneratorDtos;
using Ishtirak.Application.Models.InputModels.GeneratorInputModels;

namespace Ishtirak.Application.Services.GeneratorServices
{
    public interface IGeneratorService
    {
        Task<GeneratorDto> CreateAsync(
            GeneratorCreateInputModel model,
            CancellationToken cancellationToken);

        Task<List<GeneratorDto>> GetAllAsync(
            CancellationToken cancellationToken);

        Task<GeneratorDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken);

        Task<bool> UpdateAsync(
            long id,
            GeneratorUpdateInputModel model,
            CancellationToken cancellationToken);

        Task<bool> DeleteAsync(
            long id,
            CancellationToken cancellationToken);
    }
}
