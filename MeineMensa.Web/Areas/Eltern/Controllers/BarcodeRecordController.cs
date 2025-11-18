using MeineMensa.Entities.Models;
using MeineMensa.Entities.Repositories;
using MeineMensa.Utilities;
using MeineMensa.Web.Areas.Admin.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using QRCoder.Core;
using System.Drawing.Imaging;
using System.Security.Claims;

namespace MeineMensa.Web.Areas.Eltern.Controllers
{
    [Area("Eltern")]
    [Authorize(Roles = SD.ElternRole)]
    public class BarcodeRecordController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _env;
        private readonly IStringLocalizer<BarcodeRecordController> _localizer;

        public BarcodeRecordController(
        IUnitOfWork unitOfWork,
        IWebHostEnvironment env,
        IStringLocalizer<BarcodeRecordController> localizer)
        
        {
            _unitOfWork = unitOfWork;
            _env = env;
            _localizer = localizer;
        }

        // GET: Display all barcodes of logged-in guardian's students
        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var guardian = _unitOfWork.Guardians.GetFirstOrDefault(g => g.UserId == userId);
            if (guardian == null) return Unauthorized();

            var barcodeRecords = _unitOfWork.BarcodeRecords.GetByGuardianId(guardian.Id);

            return View(barcodeRecords);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleCredit(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var guardian = _unitOfWork.Guardians.GetFirstOrDefault(g => g.UserId == userId);
            if (guardian == null) return Unauthorized();

            var record = _unitOfWork.BarcodeRecords.GetFirstOrDefault(b => b.Id == id && b.GuardianId == guardian.Id);
            if (record == null) return NotFound();

            record.AllowCredit = !record.AllowCredit; // toggle
            _unitOfWork.Update(record);
            _unitOfWork.Complete();

            return RedirectToAction(nameof(Index));
        }


        // GET: Create new barcode for a student
        public IActionResult Create()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var guardian = _unitOfWork.Guardians.GetFirstOrDefault(g => g.UserId == userId);
            if (guardian == null) return Unauthorized();

            var students = _unitOfWork.Students.GetAll(s => s.GuardianId == guardian.Id);
            ViewBag.Students = students; // To select which student to generate barcode
            return View();
        }

        // POST: Generate barcode
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(int studentId, bool allowCredit, IFormFile? studentImageFile)
        {
            var student = _unitOfWork.Students.GetFirstOrDefault(s => s.Id == studentId);
            if (student == null) return NotFound();

           
            string barcodeValue = Guid.NewGuid().ToString("N").Substring(0, 12);

            string studentImagePath = null;
            if (studentImageFile != null && studentImageFile.Length > 0)
            {
                var folderPath = Path.Combine(_env.WebRootPath, "images", "students");
                if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                var fileName = $"student_{Guid.NewGuid()}{Path.GetExtension(studentImageFile.FileName)}";
                var filePath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    studentImageFile.CopyTo(stream);
                }

                studentImagePath = $"/images/students/{fileName}";
            }

            var barcodeRecord = new BarcodeRecord
            {
                StudentId = studentId,
                GuardianId = student.GuardianId,
                Barcode = barcodeValue,
                AllowCredit = allowCredit,
                StudentImagePath = studentImagePath, 
                BarcodeImagePath = GenerateQRCode(barcodeValue),
                CreatedAt = DateTime.Now
            };

            _unitOfWork.BarcodeRecords.Add(barcodeRecord);
            _unitOfWork.Complete();

            return RedirectToAction(nameof(Index));
        }


        // GET: Print barcode
        public IActionResult Print(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var guardian = _unitOfWork.Guardians.GetFirstOrDefault(g => g.UserId == userId);
            if (guardian == null) return Unauthorized();

            var record = _unitOfWork.BarcodeRecords.GetFirstOrDefault(b => b.Id == id && b.GuardianId == guardian.Id, "Student,Guardian");
            if (record == null) return NotFound();

            return View(record); // Use this view to display student photo + barcode + print button
        }

        // Helper: generate QRCode image and save to wwwroot/images/barcodes
        private string GenerateQRCode(string text)
        {
            using (var generator = new QRCodeGenerator())
            {
                var data = generator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);
                using (var qrCode = new QRCode(data))
                using (var bitmap = qrCode.GetGraphic(20))
                {
                    var fileName = $"barcode_{Guid.NewGuid()}.png";
                    var folderPath = Path.Combine(_env.WebRootPath, "images", "barcodes");
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    var filePath = Path.Combine(folderPath, fileName);
                    bitmap.Save(filePath, ImageFormat.Png);

                    return $"/images/barcodes/{fileName}";
                }
            }
        }
    }
}
