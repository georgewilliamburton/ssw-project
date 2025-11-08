using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using mvc2025TermProject.Data;
using mvc2025TermProject.Models;

namespace mvc2025TermProject.Controllers
{

    [Authorize]
    public class IngredientsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public IngredientsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Ingredients
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IEnumerable<IngredientIndexViewModel> ingredientList =
               await _context.Ingredients
                .Select(s =>
                new IngredientIndexViewModel()
                {
                    IngredientID = s.ID,
                    IngredientName = s.IngredientName,
                    IngredientType = s.IngredientType,
                    IsApproved = s.IsApproved
                })
                .ToListAsync();

            return View(ingredientList);

            //return View(await _context.Ingredients.ToListAsync());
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
        public async Task<IActionResult> Create([Bind("IngredientName,IngredientType")] IngredientCreateViewModel ingredient)
        {
            if (ModelState.IsValid)
            {
                if (IngredientExists(ingredient.IngredientName))
                {
                    ModelState.AddModelError("IngredientName", $"The Ingredient Name {ingredient.IngredientName} already exists");
                    return View(ingredient);
                }

                Ingredient newIngredient = new Ingredient
                {
                    IngredientName = ingredient.IngredientName,
                    IngredientType = ingredient.IngredientType,

                    IsApproved = false
                };

                _context.Add(newIngredient);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(ingredient);
        }

        // GET: Ingredients/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ingredient = await _context.Ingredients.FindAsync(id);

            if (ingredient == null)
            {
                return NotFound();
            }

            IngredientEditViewModel ingredientVM = new IngredientEditViewModel
            {
                IngredientID = ingredient.ID,
                IngredientName = ingredient.IngredientName,
                IngredientType = ingredient.IngredientType,
                IsApproved = ingredient.IsApproved
            };

            return View(ingredientVM);
        }

        // POST: Ingredients/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IngredientID,IngredientName,IngredientType,IsApproved")] IngredientEditViewModel ingredientVM)
        {
            if (!IngredientExists(ingredientVM.IngredientName, ingredientVM.IngredientID))
            {

                if (id != ingredientVM.IngredientID)
                {
                    return NotFound();
                }

                var ingredient = await _context.Ingredients.FindAsync(id);

                if (ingredient == null)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    ingredient.IngredientName = ingredientVM.IngredientName;
                    ingredient.IngredientType = ingredientVM.IngredientType;

                    try
                    {
                        

                        _context.Update(ingredient);
                        await _context.SaveChangesAsync();
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!IngredientExists(ingredient.ID))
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
                ModelState.AddModelError("IngredientName", $"The Ingredient Name {ingredientVM.IngredientName} already exists");
                return View(ingredientVM);
            }
            return View(ingredientVM);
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
        private bool IngredientExists(string? ingredientName)
        {
            return _context.Ingredients.Any(e => e.IngredientName == ingredientName);
        }

        private bool IngredientExists(string? ingredientName, int? ingredientID)
        {
            return _context.Ingredients.Any(e => e.IngredientName == ingredientName && e.ID != ingredientID);
        }

    }
}
