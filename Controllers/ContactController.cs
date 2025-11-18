using Microsoft.AspNetCore.Mvc;
using MyPortfolio.Models;
using System.Net.Mail;
using System.Net;

namespace MyPortfolio.Controllers
{
    public class ContactController : Controller
    {
        private readonly MailServices _mailService;
        public ContactController(MailServices mailService)
        {
            _mailService = mailService;
        }
        public IActionResult Contact()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Submit(ContactFormModel model)
        {
            if (!ModelState.IsValid)
                return View("Contact", model);

            try
            {
                var body = $"<p><b>Name:</b> {model.Name}</p>" +
                   $"<p><b>Email:</b> {model.Email}</p>" +
                   $"<p><b>Message:</b><br>{model.Message}</p>";

                await _mailService.SendEmailAsync("pwintphyusin1996@gmail.com",
                    "New Contact Form Submission", body);               

                TempData["Success"] = "Message sent successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Message sending failed: {ex.Message}";
            }

            return RedirectToAction("Contact");
        }
    }
}
