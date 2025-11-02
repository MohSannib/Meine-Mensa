using MeineMensa.DataAccess.Data;
using MeineMensa.Entities.Models;
using MeineMensa.Entities.Repositories;
using MeineMensa.Entities.ViewModels;
using Microsoft.EntityFrameworkCore;
using Stripe.Checkout;

namespace MeineMensa.Web.Services
{
    public class TopUpService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApplicationDbContext _context;

        public TopUpService(IUnitOfWork unitOfWork, ApplicationDbContext context)
        {
            _unitOfWork = unitOfWork;
            _context = context;
        }

        // Get all children of the logged-in guardian including their TopUps and PaymentTransactions
        public IEnumerable<Student> GetChildrenByGuardianUserId(string guardianUserId)
        {
            var guardian = _context.Guardians
                .Include(g => g.Students)
                    .ThenInclude(s => s.TopUps)
                        .ThenInclude(t => t.PaymentTransactions)
                .FirstOrDefault(g => g.User.UserName == guardianUserId);

            if (guardian == null)
                throw new Exception("Guardian not found.");

            return guardian.Students;
        }

        // Create a new TopUp for a student
        public TopUp CreateTopUp(int studentId, decimal amount)
        {
            var student = _unitOfWork.Students
                .GetFirstOrDefault(s => s.Id == studentId, "Guardian");

            if (student == null)
                throw new Exception("Student not found.");
            if (student.Guardian == null)
                throw new Exception("Guardian not found for this student.");

            var topUp = new TopUp
            {
                StudentId = student.Id,
                Amount = amount,
                Date = DateTime.Now
            };

            _unitOfWork.TopUps.Add(topUp);
            _unitOfWork.Complete();

            // Set shadow property GuardianId
            _context.Entry(topUp).Property("GuardianId").CurrentValue = student.Guardian.Id;
            _context.SaveChanges();

            return topUp;
        }

        // Create Stripe Checkout session for the TopUp
        public Session CreateStripeSession(decimal amount, string currency, string transactionId, string successUrl, string cancelUrl)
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
                SuccessUrl = successUrl,
                CancelUrl = cancelUrl
            };

            var service = new SessionService();
            return service.Create(options);
        }
    }
}
