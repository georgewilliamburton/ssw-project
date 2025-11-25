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
    public class IngredientsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public IngredientsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Ingredients
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var ingredients = await _context.Ingredients
                .Include(i => i.Owner)
                .Select(i => new IngredientIndexViewModel
                {
                    ID = i.ID,
                    DisplayIngredientName = i.ApprovedIngredientName ?? i.PendingIngredientName + " (Pending)",
                    DisplayIngredientType = GetIngredientType(i),
                    DisplayDescription = GetIngredientDescription(i),
                    Status = GetIngredientStatus(i),
                    OwnerName = i.Owner != null ? i.Owner.UserName : "Unknown"
                })
                .OrderBy(i => i.DisplayIngredientName)
                .ToListAsync();

            return View(ingredients);

        }

        // GET: Ingredients/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ingredient = await _context.Ingredients
                .Include(i => i.Owner)
                .Select(i => new IngredientDetailsViewModel
                {
                    ID = i.ID,
                    ApprovedIngredientName = i.ApprovedIngredientName,
                    ApprovedIngredientType = i.ApprovedIngredientType,
                    ApprovedDescription = i.ApprovedDescription,
                    PendingIngredientName = i.PendingIngredientName,
                    PendingIngredientType = i.PendingIngredientType,
                    PendingDescription = i.PendingDescription,
                    Status = GetIngredientStatus(i),
                    OwnerName = i.Owner != null ? i.Owner.UserName : "Unknown"
                })
                .FirstOrDefaultAsync(m => m.ID == id);

            if (ingredient == null)
            {
                return NotFound();
            }

            return View(ingredient);
        }

        // GET: Ingredients/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Ingredients/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IngredientName,IngredientType,Description")] IngredientCreateViewModel ingredientVm)
        {
            if (ModelState.IsValid)
            {
                if (IngredientExists(ingredientVm.IngredientName))
                {
                    ModelState.AddModelError("IngredientName", $"The Ingredient Name {ingredientVm.IngredientName} already exists");
                    return View(ingredientVm);
                }

                var currentUserId = _userManager.GetUserId(User);

                var newIngredient = new Ingredient
                {
                    PendingIngredientName = ingredientVm.IngredientName,
                    PendingIngredientType = ingredientVm.IngredientType,
                    PendingDescription = ingredientVm.Description,
                    Status = IngredientStatus.Pending,
                    OwnerId = currentUserId
                };

                _context.Add(newIngredient);
                await _context.SaveChangesAsync();

                TempData["Message"] = $"Ingredient'{ingredientVm.IngredientName}' created and set to Pending.";
                return RedirectToAction(nameof(Index));
            }
            return View(ingredientVm);
        }

        // GET: Ingredients/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ingredient = await _context.Ingredients
                .Include(c => c.Owner)
                .FirstOrDefaultAsync(c => c.ID == id);


            if (ingredient == null)
            {
                return NotFound();
            }

            var ingredientVm = new IngredientEditViewModel
            {
                ID = ingredient.ID,
                ApprovedIngredientName = ingredient.ApprovedIngredientName,
                ApprovedIngredientType = ingredient.ApprovedIngredientType,
                ApprovedDescription = ingredient.ApprovedDescription,
                PendingIngredientName = ingredient.PendingIngredientName,
                PendingIngredientType = ingredient.PendingIngredientType,
                PendingDescription = ingredient.PendingDescription,
                Status = GetIngredientStatus(ingredient),
                OwnerName = ingredient.Owner?.UserName ?? "Unknown"
            };

            ingredientVm.Owner = ingredient.Owner;

            return View(ingredientVm);
        }

        // POST: Ingredients/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,ApprovedIngredientName,ApprovedIngredientType,ApprovedDescription,PendingIngredientName,PendingIngredientType,PendingDescription,Status")] IngredientEditViewModel ingredientVm)
        {
            
                if (id != ingredientVm.ID)
                {
                    return NotFound();
                }

                var ingredient = await _context.Ingredients
                    .Include(c => c.Owner)
                    .FirstOrDefaultAsync(c => c.ID == id);


                if (ingredient == null)
                {
                    return NotFound();
                }
            if (!IngredientExists(ingredientVm.PendingIngredientName, ingredientVm.ID))
            { 

                if (ModelState.IsValid)
                {
                    try
                    {
                        if (ingredient.Status == IngredientStatus.Approved)
                        {
                            ingredient.PendingIngredientName = ingredientVm.PendingIngredientName;
                            ingredient.PendingIngredientType = ingredientVm.PendingIngredientType;
                            ingredient.PendingDescription = ingredientVm.PendingDescription;
                            ingredient.Status = IngredientStatus.ApprovedPendingChange;

                            TempData["Message"] = $"Changes saved in pending mode for '{ingredient.ApprovedIngredientName}'.";
                        }
                        else
                        {
                            // If still pending, overwrite pending values
                            ingredient.PendingIngredientName = ingredientVm.PendingIngredientName;
                            ingredient.PendingIngredientType = ingredientVm.PendingIngredientType;
                            ingredient.PendingDescription = ingredientVm?.PendingDescription;
                            TempData["Message"] = $"Pending ingredient '{ingredient.PendingIngredientName}' updated.";
                        }

                        _context.Update(ingredient);
                        await _context.SaveChangesAsync();
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!IngredientExists(ingredientVm.ID))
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
                if(ingredientVm.PendingIngredientName != null)
                {
                    ModelState.AddModelError("PendingIngredientName", $"The Ingredient Name {ingredientVm.PendingIngredientName} already exists");
                }
                else
                {
                    ModelState.AddModelError("PendingIngredientName", $"This Feild is Required");
                }               
            }
            ingredientVm.Owner = ingredient.Owner;
            return View(ingredientVm);
        }

        // GET: Ingredients/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ingredient = await _context.Ingredients
                    .Select(i => new IngredientDetailsViewModel
                    {
                        ID = i.ID,
                        ApprovedIngredientName = i.ApprovedIngredientName,
                        ApprovedIngredientType = i.ApprovedIngredientType,
                        ApprovedDescription = i.ApprovedDescription,
                        PendingIngredientName = i.PendingIngredientName,
                        PendingIngredientType = i.PendingIngredientType,
                        PendingDescription = i.PendingDescription,
                        Status = GetIngredientStatus(i),
                        OwnerName = i.Owner != null ? i.Owner.UserName : "Unknown"
                    })
                    .FirstOrDefaultAsync(m => m.ID == id);
            if (ingredient == null)
            {
                return NotFound();
            }

            return View(ingredient);
        }

        // POST: Ingredients/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ingredient = await _context.Ingredients.FindAsync(id);
            if (ingredient != null)
            {
                _context.Ingredients.Remove(ingredient);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool IngredientExists(int id)
        {
            return _context.Ingredients.Any(e => e.ID == id);
        }
        internal bool IngredientExists(string? ingredientName)
        {
            return _context.Ingredients.Any(e => (e.ApprovedIngredientName == ingredientName || e.PendingIngredientName == ingredientName));
        }
        internal bool IngredientExists(string? ingredientName, int? id)
        {
            return _context.Ingredients.Any(e =>
            (e.ApprovedIngredientName == ingredientName || e.PendingIngredientName == ingredientName) && e.ID != id);
        }

        static internal IngredientStatus GetIngredientStatus(Ingredient i)
        {
            if (i.ApprovedIngredientName == null
                && i.PendingIngredientName != null)
                return IngredientStatus.Pending;
            if (i.ApprovedIngredientName != null
                && (i.PendingIngredientName == null && i.PendingIngredientType == null))
                return IngredientStatus.Approved;
            if (i.ApprovedIngredientName != null
                && (i.PendingIngredientName != null || i.PendingIngredientType != null))
                return IngredientStatus.ApprovedPendingChange;
            return IngredientStatus.Pending;
        }

        static internal string GetIngredientType(Ingredient i)
        {
            if (i.ApprovedIngredientName != null)
                return i.ApprovedIngredientType!;
            return i.PendingIngredientType!;
        }

        static private string GetIngredientDescription(Ingredient i)
        {
            if (i.ApprovedIngredientName != null)
                return i.ApprovedDescription!;
            return i.PendingDescription!;
        }

    }
}
