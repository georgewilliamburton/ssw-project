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
    public class RecipeIngredientsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public RecipeIngredientsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: RecipeIngredients
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.RecipeIngredients.Include(r => r.Ingredient).Include(r => r.Recipe);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: RecipeIngredients/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipeIngredient = await _context.RecipeIngredients
                .Include(r => r.Ingredient)
                .Include(r => r.Recipe)
                .FirstOrDefaultAsync(m => m.RecipeID == id);
            if (recipeIngredient == null)
            {
                return NotFound();
            }

            return View(recipeIngredient);
        }

        // GET: RecipeIngredients/Create
        [HttpGet]
        public async Task<IActionResult> Create(int? id)
        {

            if (id == null)
            {
                return NotFound();
            }

            var recipeIngredientCreateVM = new RecipeIngredientCreateViewModel
            {
                CurrentRecipe = await _context.Recipes
                .Include(r => r.Category)
                .Include(r => r.Owner)
                .Include(r => r.Ingredients)
                .ThenInclude(ri => ri.Ingredient)
                .Where(recipe => recipe.ID == id)
                .OrderByDescending(r => r.ID)
                .FirstOrDefaultAsync()
            };

            if (id != null)
            {
                recipeIngredientCreateVM.CurrentRecipe = await _context.Recipes
                .Include(r => r.Category)
                .Include(r => r.Owner)
                .Include(r => r.Ingredients)
                .ThenInclude(ri => ri.Ingredient)
                .Where(recipe => recipe.ID == id)
                .FirstOrDefaultAsync();
                };
            
            var ingredients = await _context.Ingredients
                .Select(i => new IngredientIndexViewModel
                {
                    ID = i.ID,
                    DisplayIngredientName = i.ApprovedIngredientName ?? i.PendingIngredientName + " (Pending Ingredient)",
                    DisplayIngredientType = IngredientsController.GetIngredientType(i),
                    Status = IngredientsController.GetIngredientStatus(i)
                })
                .OrderBy(i => i.DisplayIngredientName)
                .ToListAsync();



            ViewData["IngredientID"] = new SelectList(ingredients, "ID", "DisplayIngredientName");
            //ViewData["RecipeID"] = new SelectList(_context.Recipes, "ID", "RecipeName");
            return View(recipeIngredientCreateVM);
        }

        // POST: RecipeIngredients/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int? id, [Bind("RecipeID,IngredientID,Amount,Unit")] RecipeIngredientCreateViewModel recipeIngredientVM)
        {
            if (id == null)
            {
                return NotFound();
            }

            if (!IngredientIdAndRecipeIdExists(id, recipeIngredientVM.IngredientID))
            {

                if (ModelState.IsValid)
                {


                    RecipeIngredient recipeIngredient = new RecipeIngredient
                    {
                        RecipeID = id,
                        IngredientID = recipeIngredientVM.IngredientID,
                        Amount = recipeIngredientVM.Amount,
                        Unit = recipeIngredientVM.Unit

                    };


                    _context.Add(recipeIngredient);
                    await _context.SaveChangesAsync();
                    return RedirectToAction("Create", "RecipeIngredients", new { id = id });
                }
            }
            else
            {
                
                ModelState.AddModelError("IngredientID", "This ingredient already exists in this recipe, please choose another.");
            }

            recipeIngredientVM.CurrentRecipe = await _context.Recipes
                .Include(r => r.Category)
                .Include(r => r.Owner)
                .Include(r => r.Ingredients)
                .ThenInclude(ri => ri.Ingredient)
                .Where(recipe => recipe.ID == id)
                .OrderByDescending(r => r.ID)
                .FirstOrDefaultAsync();

            var ingredients = await _context.Ingredients
                .Select(i => new IngredientIndexViewModel
                {
                    ID = i.ID,
                    DisplayIngredientName = i.ApprovedIngredientName ?? i.PendingIngredientName + " (Pending Ingredient)",
                    DisplayIngredientType = IngredientsController.GetIngredientType(i),
                    Status = IngredientsController.GetIngredientStatus(i)
                })
                .OrderBy(i => i.DisplayIngredientName)
                .ToListAsync();

            ViewData["IngredientID"] = new SelectList(ingredients, "ID", "DisplayIngredientName");
            //ViewData["RecipeID"] = new SelectList(_context.Recipes, "ID", "RecipeName", recipeIngredientVM.RecipeID);
            return View(recipeIngredientVM);
        }

        // GET: RecipeIngredients/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int? recipeID, int? ingredientID)
        {
            if (recipeID == null || ingredientID == null)
            {
                return NotFound();
            }

            var recipeIngredient = await _context.RecipeIngredients.FindAsync(recipeID, ingredientID);

            if (recipeIngredient == null)
            {
                return NotFound();
            }
            var ingredients = await _context.Ingredients
                .Select(i => new IngredientIndexViewModel
                {
                    ID = i.ID,
                    DisplayIngredientName = i.ApprovedIngredientName ?? i.PendingIngredientName + " (Pending Ingredient)",
                    DisplayIngredientType = IngredientsController.GetIngredientType(i),
                    Status = IngredientsController.GetIngredientStatus(i)
                })
                .OrderBy(i => i.DisplayIngredientName)
                .ToListAsync();

            ViewData["IngredientID"] = new SelectList(ingredients, "ID", "DisplayIngredientName"); 
            ViewData["RecipeID"] = new SelectList(_context.Recipes, "ID", "Instructions", recipeIngredient.RecipeID);
            return View(recipeIngredient);
        }

        // POST: RecipeIngredients/Edit/5   
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? recipeID, int? ingredientID, [Bind("RecipeID,IngredientID,Amount,Unit")] RecipeIngredient recipeIngredient)
        {
            if (recipeID != recipeIngredient.RecipeID || ingredientID != recipeIngredient.IngredientID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(recipeIngredient);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!IngredientIdAndRecipeIdExists(recipeIngredient.RecipeID, recipeIngredient.IngredientID))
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

            _context.Attach(recipeIngredient);

            _context.Entry(recipeIngredient).Reference(e => e.Recipe).Load();
            _context.Entry(recipeIngredient).Reference(e => e.Ingredient).Load();

            var ingredients = await _context.Ingredients
                .Select(i => new IngredientIndexViewModel
                {
                    ID = i.ID,
                    DisplayIngredientName = i.ApprovedIngredientName ?? i.PendingIngredientName + " (Pending Ingredient)",
                    DisplayIngredientType = IngredientsController.GetIngredientType(i),
                    Status = IngredientsController.GetIngredientStatus(i)
                })
                .OrderBy(i => i.DisplayIngredientName)
                .ToListAsync();

            ViewData["IngredientID"] = new SelectList(ingredients, "ID", "DisplayIngredientName"); 
            
            ViewData["RecipeID"] = new SelectList(_context.Recipes, "ID", "Instructions", recipeIngredient.RecipeID);
            return View(recipeIngredient);
        }

        // GET: RecipeIngredients/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipeIngredient = await _context.RecipeIngredients
                .Include(r => r.Ingredient)
                .Include(r => r.Recipe)
                .FirstOrDefaultAsync(m => m.RecipeID == id);
            if (recipeIngredient == null)
            {
                return NotFound();
            }

            return View(recipeIngredient);
        }

        // POST: RecipeIngredients/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            var recipeIngredient = await _context.RecipeIngredients.FindAsync(id);
            if (recipeIngredient != null)
            {
                _context.RecipeIngredients.Remove(recipeIngredient);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RecipeIngredientExists(int? id)
        {
            return _context.RecipeIngredients.Any(e => e.RecipeID == id);
        }

        private bool IngredientExists(int id)
        {
            return _context.RecipeIngredients.Any(e => e.IngredientID == id);
        }

        private bool IngredientIdAndRecipeIdExists(int? RecipeId, int? IngredientId)
        {
            return _context.RecipeIngredients.Any(e =>  e.RecipeID == RecipeId && e.IngredientID == IngredientId);
        }


    }
}
