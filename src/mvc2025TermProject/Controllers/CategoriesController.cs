using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using mvc2025TermProject.Data;
using mvc2025TermProject.Models;

namespace mvc2025TermProject.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Categories
        public async Task<IActionResult> Index()
        {
            var categories = await _context.Categories
               //.Include(c => c.Author)
               .Select(c => new CategoryIndexViewModel
               {
                   ID = c.ID,
                   DisplayCategoryName = c.ApprovedCategoryName ?? c.PendingCategoryName,
                   DisplayDescription = c.ApprovedDescription ?? c.PendingDescription,
                   Status = GetCategoryStatus(c)
                   //AuthorEmail = c.Author != null ? c.Author.Email : "Unknown"
               })
               .ToListAsync();

            return View(categories);

            //return View(await _context.Categories.ToListAsync());
        }

        // GET: Categories/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Categories
                .FirstOrDefaultAsync(m => m.ID == id);
            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // GET: Categories/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Categories/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create([Bind("ID,ApprovedCategoryName,PendingCategoryName,ApprovedDescription,PendingDescription,Status")] CategoryCreateViewModel categoryVm)
        public async Task<IActionResult> Create([Bind("CategoryName,Description,")] CategoryCreateViewModel categoryVm)
        {
            if (ModelState.IsValid)
            {

                var newCategory = new Category
                {
                    PendingCategoryName = categoryVm.CategoryName + " (Pending)",
                    PendingDescription = categoryVm.Description,
                    Status = CategoryStatus.Pending
                    //AuthorId = userId
                };

                _context.Add(newCategory);
                await _context.SaveChangesAsync();

                TempData["Message"] = $"Category '{categoryVm.CategoryName}' created and set to Pending.";
                return RedirectToAction(nameof(Index));
            }
            return View(categoryVm);
        }

        // GET: Categories/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Categories.FindAsync(id);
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
                Status = category.Status
            };

            return View(categoryVm);
            //return View(category);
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

            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    //var category = await _context.Categories.FindAsync(categoryVm.ID);
                    //if (category == null) return NotFound();

                    // if it's already approved, mark as "ApprovedPendingChange"
                    //if (category.Status == CategoryStatus.Approved)
                    // category.Status = CategoryStatus.ApprovedPendingChange;

                    //category.PendingCategoryName = categoryVm.PendingCategoryName;
                    //category.PendingDescription = categoryVm.PendingDescription;

                    // If category was approved, we create pending changes
                    if (category.Status == CategoryStatus.Approved)
                    {
                        category.PendingCategoryName = categoryVm.PendingCategoryName;
                        category.PendingDescription = categoryVm.PendingDescription;
                        category.Status = CategoryStatus.ApprovedPendingChange;

                        TempData["Message"] = $"Changes saved in pending mode for '{category.ApprovedCategoryName}'.";
                    }
                    else
                    {
                        // If still pending, overwrite pending values
                        category.PendingCategoryName = categoryVm.PendingCategoryName;
                        category.PendingDescription = categoryVm.PendingDescription;
                        TempData["Message"] = $"Pending category '{category.PendingCategoryName}' updated.";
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
            return View(categoryVm);
        }

        // GET: Categories/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Categories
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

       static private CategoryStatus GetCategoryStatus(Category c)
        {
            if (c.ApprovedCategoryName == null && c.PendingCategoryName != null)
                return CategoryStatus.Pending;
            if (c.ApprovedCategoryName != null && c.PendingCategoryName == null)
                return CategoryStatus.Approved;
            if (c.ApprovedCategoryName != null && c.PendingCategoryName != null)
                return CategoryStatus.ApprovedPendingChange;
            return CategoryStatus.Pending;
        }

    }
}
