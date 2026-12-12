
using Ishtirak.Application.Models.DTOs.CustomerDtos;
using Ishtirak.Application.Models.InputModels.CustomerInputModels;
using Ishtirak.Domains.Entities;
using Ishtirak.Domains.Repositories;

namespace Ishtirak.Application.Services.CustomerServices
{
    public class CustomerService : ICustomerService
    {
        private readonly IRepository<Customer> _customerRepository;

        public CustomerService(
            IRepository<Customer> customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<CustomerDto> CreateAsync(
            CustomerCreateInputModel model,
            CancellationToken cancellationToken)
        {
            var customer = new Customer
            {
                Name = model.Name.Trim(),
                PhoneNumber = model.PhoneNumber.Trim(),
                Address = model.Address.Trim(),
                Email = model.Email?.Trim(),
                Notes = model.Notes?.Trim()
            };

            await _customerRepository.AddAsync(
                customer, cancellationToken);

            await _customerRepository.SaveChangesAsync(
                cancellationToken);

            return MapToDto(customer);
        }

        public async Task<List<CustomerDto>> GetAllAsync(
            CancellationToken cancellationToken)
        {
            var customers = await _customerRepository
                .GetAllAsync(cancellationToken);

            return customers
                .Select(MapToDto)
                .ToList();
        }

        public async Task<CustomerDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken)
        {
            var customer = await _customerRepository
                .GetOneByFilter(
                    x => x.ID == id,
                    "",
                    cancellationToken);

            if (customer == null)
                return null;

            return MapToDto(customer);
        }

        public async Task<bool> UpdateAsync(
            long id,
            CustomerUpdateInputModel model,
            CancellationToken cancellationToken)
        {
            var customer = await _customerRepository
                .GetOneByFilter(
                    x => x.ID == id,
                    "",
                    cancellationToken);

            if (customer == null)
                return false;

            customer.Name = model.Name.Trim();
            customer.PhoneNumber = model.PhoneNumber.Trim();
            customer.Address = model.Address.Trim();
            customer.Email = model.Email?.Trim();
            customer.Notes = model.Notes?.Trim();

            await _customerRepository.SaveChangesAsync(
                cancellationToken);

            return true;
        }

        public async Task<bool> DeleteAsync(
            long id,
            CancellationToken cancellationToken)
        {
            var customer = await _customerRepository
                .GetOneByFilter(
                    x => x.ID == id,
                    "",
                    cancellationToken);

            if (customer == null)
                return false;

            customer.IsDeleted = true;

            await _customerRepository.SaveChangesAsync(
                cancellationToken);

            return true;
        }

        private static CustomerDto MapToDto(Customer customer)
        {
            return new CustomerDto
            {
                ID = customer.ID,
                Name = customer.Name,
                PhoneNumber = customer.PhoneNumber,
                Address = customer.Address,
                Email = customer.Email,
                Notes = customer.Notes,
                CreatedAt = customer.CreatedAt
            };
        }
    }
}
