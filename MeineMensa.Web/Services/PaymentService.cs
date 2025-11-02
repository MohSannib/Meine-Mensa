using MeineMensa.Entities.Models;
using MeineMensa.Entities.Repositories;
using MeineMensa.Entities.ViewModels;
using MeineMensa.Utilities;
using Microsoft.Extensions.Options;
using Stripe.Checkout;

namespace MeineMensa.Web.Services
{
    public class PaymentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly AppSettings _appSettings;

        public PaymentService(IUnitOfWork unitOfWork, IOptions<AppSettings> appSettings)
        {
            _unitOfWork = unitOfWork;
            _appSettings = appSettings.Value;
        }

        // Create PaymentTransaction
        public PaymentTransaction CreatePaymentTransaction(TopUp topUp, string transactionId, decimal amount)
        {
            var payment = new PaymentTransaction
            {
                TopUp = topUp,
                TopUpId = topUp.Id,
                TransactionId = transactionId,
                Amount = amount,
                Status = PaymentStatus.Offen, // Initially pending
                CreatedAt = DateTime.Now
            };

            _unitOfWork.PaymentTransactions.Add(payment);
            _unitOfWork.Complete();

            return payment;
        }

        // Create Stripe Checkout session
        public Session CreateStripeSession(decimal amount, string currency, string transactionId)
        {
            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>
                {
                    new SessionLineItemOptions
                    {
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            UnitAmountDecimal = amount * 100,
                            Currency = currency,
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = "TopUp Balance"
                            }
                        },
                        Quantity = 1
                    }
                },
                Mode = "payment",
                SuccessUrl = $"{_appSettings.Domain}/Eltern/TopUp/Success?transactionId={transactionId}",
                CancelUrl = $"{_appSettings.Domain}/Eltern/TopUp/Cancel?transactionId={transactionId}"
            };

            var service = new SessionService();
            return service.Create(options);
        }

        // Mark transaction as paid
        public void MarkTransactionAsPaid(string transactionId)
        {
            var payment = _unitOfWork.PaymentTransactions
                .GetFirstOrDefault(p => p.TransactionId == transactionId);

            if (payment != null)
            {
                payment.Status = PaymentStatus.Bezahlt;
                _unitOfWork.Complete();
            }
        }

        // Mark transaction as failed
        public void MarkTransactionAsFailed(string transactionId)
        {
            var payment = _unitOfWork.PaymentTransactions
                .GetFirstOrDefault(p => p.TransactionId == transactionId);

            if (payment != null)
            {
                payment.Status = PaymentStatus.Fehlgeschlagen;
                _unitOfWork.Complete();
            }
        }
    }
}
