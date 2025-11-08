using Microsoft.AspNetCore.Authorization;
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

    [Authorize]
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public CategoriesController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Categories
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IEnumerable<CategoryIndexViewModel> categoryList =
               await _context.Categories
               .Select(c =>
                   new CategoryIndexViewModel()
                   {
                       CategoryID = c.ID,
                       CategoryName = c.CategoryName,
                       CategoryDescription = c.CategoryDescription,
                       IsApproved = c.IsApproved
                   })
               .ToListAsync();

            return View(categoryList);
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
        public async Task<IActionResult> Create([Bind("CategoryName,CategoryDescription")] CategoryCreateViewModel categoryVM)
        {

            if (!CategoryNameExists(categoryVM.CategoryName))
            {
                if (ModelState.IsValid)
                {
                    Category category = new Category
                    {
                        CategoryName = categoryVM.CategoryName,
                        CategoryDescription = categoryVM.CategoryDescription,
                        IsApproved = false
                    };

                    _context.Add(category);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }

            }
            else
            {
                ModelState.AddModelError("CategoryName", $"The category '{categoryVM.CategoryName}' already exists.");
                
            }
        
                return View(categoryVM);
        }

        // GET: Categories/Edit/5
        [HttpGet]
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

            CategoryEditViewModel categoryEditVM = new CategoryEditViewModel
            {
                CategoryID = category.ID,
                CategoryName = category.CategoryName,
                CategoryDescription = category.CategoryDescription,
                IsApproved = category.IsApproved
            };

            return View(categoryEditVM);
        }

        // POST: Categories/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CategoryID,CategoryName,CategoryDescription,IsApproved")] CategoryEditViewModel categoryEditVM)
        {

            if (!CategoryNameAndIDExists(categoryEditVM.CategoryName, categoryEditVM.CategoryID))
            {

                if (id != categoryEditVM.CategoryID)
                {
                    return NotFound();
                }

                var category = await _context.Categories.FindAsync(id);

                if (category == null)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {

                    category.CategoryName = categoryEditVM.CategoryName;
                    category.CategoryDescription = categoryEditVM.CategoryDescription;

                    try
                    {
                        _context.Update(category);
                        await _context.SaveChangesAsync();
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!CategoryExists(category.ID))
                        {
                            return NotFound();
                        }
                        else
                        {
                            throw;
                        }
                    }
                    return RedirectToAction(nameof(Index));
                }

            } 
            else
            {
                ModelState.AddModelError("CategoryName", $"The category '{categoryEditVM.CategoryName}' already exists.");
                return View(categoryEditVM);
            }
                return View(categoryEditVM);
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

        private bool CategoryNameExists(string? categoryName)
        {
            return _context.Categories.Any(e => e.CategoryName == categoryName);
        }
        private bool CategoryNameAndIDExists(string? categoryName, int? categoryId)
        {
            return _context.Categories.Any(e => e.CategoryName == categoryName && e.ID != categoryId);
        }
    }
}
