
using Ishtirak.Application.Models.DTOs.InvoiceDtos;
using Ishtirak.Application.Models.InputModels.InvoiceInputModels;
using Ishtirak.Domains.Entities;
using Ishtirak.Domains.Repositories;

namespace Ishtirak.Application.Services.InvoiceServices
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IRepository<Invoice> _invoiceRepository;
        private readonly IRepository<Subscription> _subscriptionRepository;

        private const string Includes =
            "Subscription.Customer,Subscription.Generator,Subscription.SubscriptionPlan";

        public InvoiceService(
            IRepository<Invoice> invoiceRepository,
            IRepository<Subscription> subscriptionRepository)
        {
            _invoiceRepository = invoiceRepository;
            _subscriptionRepository = subscriptionRepository;
        }

        public async Task<InvoiceDto> CreateAsync(
            InvoiceCreateInputModel model,
            CancellationToken cancellationToken)
        {
            ValidateDates(model.IssueDate, model.DueDate);

            var subscription = await _subscriptionRepository.GetOneByFilter(
                x => x.ID == model.SubscriptionId,
                "Customer,Generator,SubscriptionPlan",
                cancellationToken);

            if (subscription == null)
                throw new ArgumentException(
                    "Subscription does not exist.");

            if (!subscription.IsActive)
                throw new ArgumentException(
                    "Subscription is inactive.");

            var billingStart = new DateTime(
                model.BillingYear, model.BillingMonth, 1);

            var billingEnd = billingStart.AddMonths(1);

            if (subscription.StartDate >= billingEnd ||
                (subscription.EndDate.HasValue &&
                 subscription.EndDate.Value < billingStart))
            {
                throw new ArgumentException(
                    "Subscription is not valid for this billing period.");
            }

            var existingInvoice = await _invoiceRepository.GetOneByFilter(
                x => x.SubscriptionId == model.SubscriptionId
                    && x.BillingYear == model.BillingYear
                    && x.BillingMonth == model.BillingMonth,
                "",
                cancellationToken);

            if (existingInvoice != null)
                throw new ArgumentException(
                    "An invoice already exists for this billing period.");

            var invoice = new Invoice
            {
                SubscriptionId = model.SubscriptionId,
                InvoiceNumber = "TMP-" + Guid.NewGuid().ToString("N"),
                BillingYear = model.BillingYear,
                BillingMonth = model.BillingMonth,
                IssueDate = model.IssueDate,
                DueDate = model.DueDate,
                Amount = subscription.MonthlyPrice,
                Currency = subscription.Currency,
                PaidAmount = 0,
                Status = "Unpaid",
                Notes = model.Notes?.Trim()
            };

            await _invoiceRepository.AddAsync(
                invoice, cancellationToken);

            await _invoiceRepository.SaveChangesAsync(
                cancellationToken);

            invoice.InvoiceNumber = $"INV-{invoice.ID:D6}";

            await _invoiceRepository.SaveChangesAsync(
                cancellationToken);

            var savedInvoice = await _invoiceRepository.GetOneByFilter(
                x => x.ID == invoice.ID,
                Includes,
                cancellationToken);

            return MapToDto(savedInvoice!);
        }

        public async Task<List<InvoiceDto>> GetAllAsync(
            CancellationToken cancellationToken)
        {
            var invoices = await _invoiceRepository.GetAllAsync(
                cancellationToken,
                Includes);

            return invoices.Select(MapToDto).ToList();
        }

        public async Task<InvoiceDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken)
        {
            var invoice = await _invoiceRepository.GetOneByFilter(
                x => x.ID == id,
                Includes,
                cancellationToken);

            return invoice == null
                ? null
                : MapToDto(invoice);
        }

        public async Task<bool> UpdateAsync(
            long id,
            InvoiceUpdateInputModel model,
            CancellationToken cancellationToken)
        {
            var invoice = await _invoiceRepository.GetOneByFilter(
                x => x.ID == id,
                "",
                cancellationToken);

            if (invoice == null)
                return false;

            if (invoice.PaidAmount > 0)
                throw new ArgumentException(
                    "An invoice with payments cannot be updated.");

            ValidateDates(model.IssueDate, model.DueDate);

            invoice.IssueDate = model.IssueDate;
            invoice.DueDate = model.DueDate;
            invoice.Notes = model.Notes?.Trim();

            await _invoiceRepository.SaveChangesAsync(
                cancellationToken);

            return true;
        }

        public async Task<bool> DeleteAsync(
            long id,
            CancellationToken cancellationToken)
        {
            var invoice = await _invoiceRepository.GetOneByFilter(
                x => x.ID == id,
                "",
                cancellationToken);

            if (invoice == null)
                return false;

            if (invoice.PaidAmount > 0)
                throw new ArgumentException(
                    "An invoice with payments cannot be deleted.");

            invoice.IsDeleted = true;

            await _invoiceRepository.SaveChangesAsync(
                cancellationToken);

            return true;
        }

        private static void ValidateDates(
            DateTime issueDate,
            DateTime dueDate)
        {
            if (issueDate == default)
                throw new ArgumentException(
                    "Issue date is required.");

            if (dueDate == default)
                throw new ArgumentException(
                    "Due date is required.");

            if (dueDate < issueDate)
                throw new ArgumentException(
                    "Due date cannot be earlier than issue date.");
        }

        private static InvoiceDto MapToDto(
            Invoice invoice)
        {
            var subscription = invoice.Subscription;

            return new InvoiceDto
            {
                ID = invoice.ID,
                InvoiceNumber = invoice.InvoiceNumber,
                SubscriptionId = invoice.SubscriptionId,
                CustomerId = subscription.CustomerId,
                CustomerName = subscription.Customer.Name,
                GeneratorName = subscription.Generator.Name,
                SubscriptionPlanName =
                    subscription.SubscriptionPlan.Name,
                BillingYear = invoice.BillingYear,
                BillingMonth = invoice.BillingMonth,
                IssueDate = invoice.IssueDate,
                DueDate = invoice.DueDate,
                Amount = invoice.Amount,
                Currency = invoice.Currency,
                PaidAmount = invoice.PaidAmount,
                RemainingAmount = invoice.Amount - invoice.PaidAmount,
                Status = invoice.Status,
                Notes = invoice.Notes,
                CreatedAt = invoice.CreatedAt
            };
        }
    }
}
