using MeineMensa.Entities.Models;
using MeineMensa.Entities.ViewModels;
using MeineMensa.Utilities;
using MeineMensa.Web.Areas.Admin.Controllers;
using MeineMensa.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace MeineMensa.Web.Areas.Eltern.Controllers
{
    [Area("Eltern")]
    [Authorize(Roles = SD.ElternRole)]
    public class TopUpController : Controller
    {
        private readonly TopUpService _topUpService;
        private readonly PaymentService _paymentService;
        private readonly AppSettings _appSettings;
        private readonly IStringLocalizer<TopUpController> _localizer;

        public TopUpController(
            TopUpService topUpService,
            PaymentService paymentService,
            IOptions<AppSettings> appSettings,
            IStringLocalizer<TopUpController> localizer)
            
        {
            _topUpService = topUpService;
            _paymentService = paymentService;
            _appSettings = appSettings.Value;
            _localizer = localizer;
        }

        public IActionResult Index()
        {
            var guardianUserId = User.Identity.Name;
            var children = _topUpService.GetChildrenByGuardianUserId(guardianUserId);
            return View(children);
        }

        public IActionResult Create(int studentId)
        {
            ViewBag.StudentId = studentId;
            return View();
        }

        [HttpPost]
        public IActionResult Create(int studentId, decimal amount)
        {
            var topUp = _topUpService.CreateTopUp(studentId, amount);
            var transactionId = Guid.NewGuid().ToString();

            _paymentService.CreatePaymentTransaction(topUp, transactionId, amount);

            var session = _paymentService.CreateStripeSession(amount, "eur", transactionId);
            return Redirect(session.Url);
        }

        // Success page after payment
        public IActionResult Success(string transactionId)
        {
            _paymentService.MarkTransactionAsPaid(transactionId);
            ViewBag.Message = _localizer["PaymentSuccessful"];
            return View(); 
        }

        // Cancel page after payment
        public IActionResult Cancel(string transactionId)
        {
            _paymentService.MarkTransactionAsFailed(transactionId);
            ViewBag.Message = _localizer["PaymentCanceled"];
            return View(); 
        }

    }
}
