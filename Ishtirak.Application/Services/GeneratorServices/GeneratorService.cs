
using Ishtirak.Application.Models.DTOs.GeneratorDtos;
using Ishtirak.Application.Models.InputModels.GeneratorInputModels;
using Ishtirak.Domains.Entities;
using Ishtirak.Domains.Repositories;

namespace Ishtirak.Application.Services.GeneratorServices
{
    public class GeneratorService : IGeneratorService
    {
        private readonly IRepository<Generator> _generatorRepository;

        public GeneratorService(
            IRepository<Generator> generatorRepository)
        {
            _generatorRepository = generatorRepository;
        }

        public async Task<GeneratorDto> CreateAsync(
            GeneratorCreateInputModel model,
            CancellationToken cancellationToken)
        {
            var generator = new Generator
            {
                Name = model.Name.Trim(),
                Location = model.Location.Trim(),
                CapacityKVA = model.CapacityKVA,
                IsActive = model.IsActive,
                Description = model.Description?.Trim()
            };

            await _generatorRepository.AddAsync(
                generator, cancellationToken);

            await _generatorRepository.SaveChangesAsync(
                cancellationToken);

            return MapToDto(generator);
        }

        public async Task<List<GeneratorDto>> GetAllAsync(
            CancellationToken cancellationToken)
        {
            var generators = await _generatorRepository
                .GetAllAsync(cancellationToken);

            return generators
                .Select(MapToDto)
                .ToList();
        }

        public async Task<GeneratorDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken)
        {
            var generator = await _generatorRepository
                .GetOneByFilter(
                    x => x.ID == id,
                    "",
                    cancellationToken);

            if (generator == null)
                return null;

            return MapToDto(generator);
        }

        public async Task<bool> UpdateAsync(
            long id,
            GeneratorUpdateInputModel model,
            CancellationToken cancellationToken)
        {
            var generator = await _generatorRepository
                .GetOneByFilter(
                    x => x.ID == id,
                    "",
                    cancellationToken);

            if (generator == null)
                return false;

            generator.Name = model.Name.Trim();
            generator.Location = model.Location.Trim();
            generator.CapacityKVA = model.CapacityKVA;
            generator.IsActive = model.IsActive;
            generator.Description = model.Description?.Trim();

            await _generatorRepository.SaveChangesAsync(
                cancellationToken);

            return true;
        }

        public async Task<bool> DeleteAsync(
            long id,
            CancellationToken cancellationToken)
        {
            var generator = await _generatorRepository
                .GetOneByFilter(
                    x => x.ID == id,
                    "",
                    cancellationToken);

            if (generator == null)
                return false;

            generator.IsDeleted = true;

            await _generatorRepository.SaveChangesAsync(
                cancellationToken);

            return true;
        }

        private static GeneratorDto MapToDto(
            Generator generator)
        {
            return new GeneratorDto
            {
                ID = generator.ID,
                Name = generator.Name,
                Location = generator.Location,
                CapacityKVA = generator.CapacityKVA,
                IsActive = generator.IsActive,
                Description = generator.Description,
                CreatedAt = generator.CreatedAt
            };
        }
    }
}
