using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PROJEKATgAspDotNet.Data;
using PROJEKATgAspDotNet.Models;
using System.Diagnostics;

namespace PROJEKATgAspDotNet.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult Sponsor()
        {
            return View();
        }

        public IActionResult OtherProducts()
        {
            return View();
        }

        public IActionResult FAQ()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Contact()
        {
            var types = await _context.InquiryTypes
                .OrderBy(t => t.Id)
                .ToListAsync();

            ViewBag.InquiryTypes = new SelectList(types, "Id", "Name");
            return View(new ContactFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(ContactFormViewModel form)
        {
            if (!ModelState.IsValid)
            {
                var types = await _context.InquiryTypes
                    .OrderBy(t => t.Id)
                    .ToListAsync();

                ViewBag.InquiryTypes = new SelectList(types, "Id", "Name", form.SelectedInquiryTypeId);
                return View(form);
            }

            var selectedType = await _context.InquiryTypes
                .FirstOrDefaultAsync(t => t.Id == form.SelectedInquiryTypeId);

            var request = new ProctoringContactRequest
            {
                ExamSubject = form.ExamSubject,
                Email = form.Email,
                InquiryTypeName = selectedType?.Name ?? "General",
                Message = form.Message,
                SubmittedAt = DateTime.UtcNow
            };

            _context.ContactRequests.Add(request);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Proctoring request saved to database.";
            return RedirectToAction(nameof(Contact));
        }
    }
}