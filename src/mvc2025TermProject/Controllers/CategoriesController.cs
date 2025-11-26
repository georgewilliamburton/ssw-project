using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using mvc2025TermProject.Data;
using mvc2025TermProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace mvc2025TermProject.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CategoriesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Categories
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var categories = await _context.Categories
               .Include(c => c.Owner)
               .Select(c => new CategoryIndexViewModel
               {
                   ID = c.ID,
                   DisplayCategoryName = c.ApprovedCategoryName ?? c.PendingCategoryName + " (Pending)",
                   DisplayDescription = GetCategoryDescription(c),
                   Status = GetCategoryStatus(c),                 
                   OwnerID = c.Owner != null ? c.Owner.UserName : "Unknown"
               })
               .OrderBy(c => c.DisplayCategoryName)
               .ToListAsync();

            return View(categories);
        }

        // GET: Categories/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Categories
                .Include(c => c.Owner)
                .Select(c => new CategoryDetailsViewModel
                {
                    ID = c.ID,
                    ApprovedCategoryName = c.ApprovedCategoryName,
                    ApprovedDescription = c.ApprovedDescription,
                    PendingCategoryName = c.PendingCategoryName,
                    PendingDescription = c.PendingDescription,
                    Status = GetCategoryStatus(c),
                    OwnerID = c.Owner != null ? c.Owner.Email : "Unknown"
                })
                .FirstOrDefaultAsync(m => m.ID == id);

            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // GET: Categories/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Categories/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CategoryName,Description")] CategoryCreateViewModel categoryVm)
        {
            if (ModelState.IsValid)
            {

                if (CategoryExists(categoryVm.CategoryName))
                {
                    ModelState.AddModelError("CategoryName", $"The Category Name {categoryVm.CategoryName} already exists");
                    return View(categoryVm);
                }

                var currentUserId = _userManager.GetUserId(User);

                var newCategory = new Category
                {
                    PendingCategoryName = categoryVm.CategoryName,
                    PendingDescription = categoryVm.Description,
                    Status = CategoryStatus.Pending,
                    OwnerId = currentUserId
                };

                _context.Add(newCategory);
                await _context.SaveChangesAsync();

                TempData["CategoryMessage"] = $"Category '{categoryVm.CategoryName}' created and set to Pending.";
                return RedirectToAction(nameof(Index));
            }
            return View(categoryVm);
        }

        // GET: Categories/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Categories
                .Include(c => c.Owner)
                .FirstOrDefaultAsync(c => c.ID == id);

            if (category == null)
            {
                return NotFound();
            }

            var categoryVm = new CategoryEditViewModel
            {
                ID = category.ID,
                ApprovedCategoryName = category.ApprovedCategoryName,
                ApprovedDescription = category.ApprovedDescription,
                PendingCategoryName = category.PendingCategoryName,
                PendingDescription = category.PendingDescription,
                Status = GetCategoryStatus(category),
                OwnerID = category.Owner?.UserName ?? "UnKnown"
            };

            //ViewData["Owner"] = category.Owner!.UserName;
            categoryVm.Owner = category.Owner;
            return View(categoryVm);
        }

        // POST: Categories/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,ApprovedCategoryName,PendingCategoryName,ApprovedDescription,PendingDescription,Status")] CategoryEditViewModel categoryVm)
        {
            if (id != categoryVm.ID)
            {
                return NotFound();
            }

            var category = await _context.Categories
                .Include(c => c.Owner)
                .FirstOrDefaultAsync(c => c.ID == id);

            if (category == null)
            {
                return NotFound();
            }

            if (!CategoryExists(categoryVm.PendingCategoryName, categoryVm.ID))
            {
                if (ModelState.IsValid)
                {
                    try
                    {
                        // If category was approved, we create pending changes
                        if (category.Status == CategoryStatus.Approved)
                        {
                            category.PendingCategoryName = categoryVm.PendingCategoryName;
                            category.PendingDescription = categoryVm.PendingDescription;
                            category.Status = CategoryStatus.ApprovedPendingChange;

                            TempData["CategoryMessage"] = $"Changes saved in pending mode for '{category.ApprovedCategoryName}'.";
                        }
                        else
                        {
                            // If still pending, overwrite pending values
                            category.PendingCategoryName = categoryVm.PendingCategoryName;
                            category.PendingDescription = categoryVm.PendingDescription;
                            TempData["CategoryMessage"] = $"Pending category '{category.PendingCategoryName}' updated.";
                        }

                        _context.Update(category);
                        await _context.SaveChangesAsync();
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!CategoryExists(categoryVm.ID))
                        {
                            return NotFound();
                        }
                        else
                        {
                            throw;
                        }
                    }
                    //TempData["Message"] = $"Changes to category '{categoryVm.ApprovedCategoryName ?? categoryVm.PendingCategoryName}' submitted for review.";
                    return RedirectToAction(nameof(Index));
                }
            }
            else
            {
                if (categoryVm.PendingCategoryName != null)
                {
                    ModelState.AddModelError("PendingCategoryName", $"The Category Name {categoryVm.PendingCategoryName} already exists");
                }
                else
                {
                    ModelState.AddModelError("PendingCategoryName", $"This Feild is Required");
                }
            }

            categoryVm.Owner = category.Owner;
            //_context.Attach(categoryVm);
            //_context.Entry(categoryVm).Reference(e => e.Owner.UserName).Load();

            //ViewData["Owner"] = category.Owner!.UserName;

            return View(categoryVm);
        }

        // GET: Categories/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Categories
                 .Select(c => new CategoryDetailsViewModel
                 {
                     ID = c.ID,
                     ApprovedCategoryName = c.ApprovedCategoryName,
                     ApprovedDescription = c.ApprovedDescription,
                     PendingCategoryName = c.PendingCategoryName,
                     PendingDescription = c.PendingDescription,
                     Status = GetCategoryStatus(c),
                     OwnerID = c.Owner != null ? c.Owner.Email : "Unknown"
                 })
                .FirstOrDefaultAsync(m => m.ID == id);
            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // POST: Categories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category != null)
            {
                _context.Categories.Remove(category);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CategoryExists(int id)
        {
            return _context.Categories.Any(e => e.ID == id);
        }
        private bool CategoryExists(string? categoryName)
        {
            return _context.Categories.Any(e => (e.ApprovedCategoryName == categoryName || e.PendingCategoryName == categoryName));
        }
        private bool CategoryExists(string? categoryName, int? id)
        {
            return _context.Categories.Any(e =>
            (e.ApprovedCategoryName == categoryName || e.PendingCategoryName == categoryName) && e.ID != id);
        }

        static internal CategoryStatus GetCategoryStatus(Category c)
        {
            if (c.ApprovedCategoryName == null
                && c.PendingCategoryName != null)
                return CategoryStatus.Pending;
            if (c.ApprovedCategoryName != null
                && (c.PendingCategoryName == null && c.PendingDescription == null))
                return CategoryStatus.Approved;
            if (c.ApprovedCategoryName != null
                && (c.PendingCategoryName != null || c.PendingDescription != null))
                return CategoryStatus.ApprovedPendingChange;
            return CategoryStatus.Pending;
        }

        static internal string GetCategoryDescription(Category c)
        {
            if (c.ApprovedCategoryName != null)
                return c.ApprovedDescription!;
            return c.PendingDescription!;
        }

    }
}
