
using Ishtirak.Application.Models.DTOs.PaymentDtos;
using Ishtirak.Application.Models.InputModels.PaymentInputModels;
using Ishtirak.Domains.Entities;
using Ishtirak.Domains.Repositories;

namespace Ishtirak.Application.Services.PaymentServices
{
    public class PaymentService : IPaymentService
    {
        private readonly IRepository<Payment> _paymentRepository;
        private readonly IRepository<Invoice> _invoiceRepository;

        private const string Includes =
            "Invoice.Subscription.Customer";

        public PaymentService(
            IRepository<Payment> paymentRepository,
            IRepository<Invoice> invoiceRepository)
        {
            _paymentRepository = paymentRepository;
            _invoiceRepository = invoiceRepository;
        }

        public async Task<PaymentDto> CreateAsync(
            PaymentCreateInputModel model,
            CancellationToken cancellationToken)
        {
            ValidatePaymentDate(model.PaymentDate);

            if (model.Amount <= 0)
                throw new ArgumentException(
                    "Payment amount must be greater than zero.");

            long paymentId = 0;

            await _paymentRepository.ExecuteInTransactionAsync(
                async ct =>
                {
                    var invoice =
                        await _invoiceRepository.GetOneByFilter(
                            x => x.ID == model.InvoiceId,
                            "",
                            ct);

                    if (invoice == null)
                        throw new ArgumentException(
                            "Invoice does not exist.");

                    decimal remaining =
                        invoice.Amount - invoice.PaidAmount;

                    if (model.Amount > remaining)
                        throw new ArgumentException(
                            "Payment exceeds the remaining invoice balance.");

                    var payment = new Payment
                    {
                        InvoiceId = invoice.ID,
                        Amount = model.Amount,
                        PaymentDate = model.PaymentDate,
                        PaymentMethod = model.PaymentMethod,
                        ReferenceNumber =
                            model.ReferenceNumber?.Trim(),
                        Notes = model.Notes?.Trim()
                    };

                    await _paymentRepository.AddAsync(payment, ct);

                    invoice.PaidAmount += model.Amount;

                    UpdateInvoiceStatus(invoice);

                    await _paymentRepository.SaveChangesAsync(ct);

                    paymentId = payment.ID;
                },
                cancellationToken);

            var saved = await _paymentRepository.GetOneByFilter(
                x => x.ID == paymentId,
                Includes,
                cancellationToken);

            return MapToDto(saved!);
        }

        public async Task<List<PaymentDto>> GetAllAsync(
            CancellationToken cancellationToken)
        {
            var payments = await _paymentRepository.GetAllAsync(
                cancellationToken,
                Includes);

            return payments.Select(MapToDto).ToList();
        }

        public async Task<PaymentDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken)
        {
            var payment = await _paymentRepository.GetOneByFilter(
                x => x.ID == id,
                Includes,
                cancellationToken);

            return payment == null
                ? null
                : MapToDto(payment);
        }

        public async Task<bool> UpdateAsync(
            long id,
            PaymentUpdateInputModel model,
            CancellationToken cancellationToken)
        {
            ValidatePaymentDate(model.PaymentDate);

            var payment = await _paymentRepository.GetOneByFilter(
                x => x.ID == id,
                "",
                cancellationToken);

            if (payment == null)
                return false;

            payment.PaymentDate = model.PaymentDate;
            payment.PaymentMethod = model.PaymentMethod;
            payment.ReferenceNumber =
                model.ReferenceNumber?.Trim();
            payment.Notes = model.Notes?.Trim();

            await _paymentRepository.SaveChangesAsync(
                cancellationToken);

            return true;
        }

        public async Task<bool> DeleteAsync(
            long id,
            CancellationToken cancellationToken)
        {
            // Financial payments should not be deleted.
            // Use a controlled reversal workflow instead.
            var payment = await _paymentRepository.GetOneByFilter(
                x => x.ID == id,
                "",
                cancellationToken);

            if (payment == null)
                return false;

            throw new InvalidOperationException(
                "Payments cannot be deleted. A payment reversal workflow is required.");
        }

        private static void ValidatePaymentDate(
            DateTime paymentDate)
        {
            if (paymentDate == default)
                throw new ArgumentException(
                    "Payment date is required.");
        }

        private static void UpdateInvoiceStatus(
            Invoice invoice)
        {
            if (invoice.PaidAmount <= 0)
            {
                invoice.Status = "Unpaid";
            }
            else if (invoice.PaidAmount < invoice.Amount)
            {
                invoice.Status = "PartiallyPaid";
            }
            else
            {
                invoice.Status = "Paid";
            }
        }

        private static PaymentDto MapToDto(
            Payment payment)
        {
            var invoice = payment.Invoice;

            return new PaymentDto
            {
                ID = payment.ID,
                InvoiceId = payment.InvoiceId,
                InvoiceNumber = invoice.InvoiceNumber,
                CustomerId = invoice.Subscription.CustomerId,
                CustomerName =
                    invoice.Subscription.Customer.Name,
                Amount = payment.Amount,
                Currency = invoice.Currency,
                PaymentDate = payment.PaymentDate,
                PaymentMethod = payment.PaymentMethod,
                ReferenceNumber = payment.ReferenceNumber,
                Notes = payment.Notes,
                InvoiceAmount = invoice.Amount,
                InvoicePaidAmount = invoice.PaidAmount,
                InvoiceRemainingAmount =
                    invoice.Amount - invoice.PaidAmount,
                InvoiceStatus = invoice.Status,
                CreatedAt = payment.CreatedAt
            };
        }
    }
}
