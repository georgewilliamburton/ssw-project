using EmailServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using mvc2025TermProject.Models;

namespace mvc2025TermProject.Controllers
{
    [Authorize]
    public class ReportController : Controller
    {

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailSender _emailSender;

        public ReportController(UserManager<ApplicationUser> userManager, IEmailSender emailSender)
        {
            _userManager = userManager;
            _emailSender = emailSender;
        }

        // GET: Report/Create
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Create(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reportVM = new ReportRecipeViewModel
            {
                RecipeID = id
            };
           
            return View(reportVM);
        }

        // POST: Report/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // Ensure your bind string matches your ViewModel fields
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ReportRecipeViewModel reportVM, int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {

                string? reason = reportVM.Reason;
                string? fullName = reportVM.FullName;
                string? email = reportVM.Email;
                string? url = $"Recipes/RecipeIndexDetails/{id}";

                var welcomeMessage =
                new EmailMessage(new string[] { "admin@teamstarbright.ca" },
                $"Recipe Report {url}",
                $"Reporters Name: {fullName} \n Reporters Email: {email} \n Recipe URL: {url} \n Reason: {reason}");

                _emailSender.SendEmail(welcomeMessage);
                TempData["Report"] = "Thank you for your report, an administrator will respond once the report has been thoroughly reviewed.";
                return RedirectToAction("RecipeIndexDetails", "Recipes", new {id = reportVM.RecipeID});
                
            }

            
            return View(reportVM);

        }
    }
}
