using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using mvc2025TermProject.Data;
using mvc2025TermProject.Models;

namespace mvc2025TermProject.Controllers
{
    [Authorize]
    public class RecipesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RecipesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Recipes
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            IEnumerable<RecipeIndexViewModel> recipeList =
               _context.Recipes.Select(s =>
                   new RecipeIndexViewModel()
                   {
                       RecipeID = s.ID,
                       RecipeName = s.RecipeName,
                       Category = s.Category,
                       Owner = s.Owner,
                       Instructions = s.Instructions,
                       Tips = s.Tips,
                       Servings = s.Serving,
                       PrepTimeMinutes = s.PreparationTime,
                       CookTimeMinutes = s.CookingTime,
                       Temperature = s.Temperature,
                       Image = "Image Awaiting Approval",
                       CreationDate = s.CreationDate,
                       RecipeStatus = s.Status.ToString()
                   }
                );

            //var applicationDbContext = _context.Recipes.Include(r => r.Category).Include(r => r.Owner);

            return View(recipeList.ToList());

        }

        // GET: Recipes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipe = await _context.Recipes
                .Include(r => r.Category)
                .Include(r => r.Owner)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (recipe == null)
            {
                return NotFound();
            }

            return View(recipe);
        }

        // GET: Recipes/Create
        public IActionResult Create()
        {
            ViewData["CategoryID"] = new SelectList(_context.Categories, "ID", "CategoryName");
            ViewData["OwnerID"] = new SelectList(_context.Users, "Id", "UserName");
            return View();
        }

        // POST: Recipes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // Ensure your bind string matches your ViewModel fields
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RecipeName,CategoryID,OwnerID,Instructions,Tips,Servings,PrepTimeMinutes,CookingTime,Temperature")] RecipeCreateViewModel recipeVM)
        {
            if (ModelState.IsValid)
            {
                Recipe recipe = new Recipe
                {
                    RecipeName = recipeVM.RecipeName,
                    CategoryID = recipeVM.CategoryID,
                    OwnerId = recipeVM.OwnerID,
                    Instructions = recipeVM.Instructions,
                    Tips = recipeVM.Tips,
                    Serving = recipeVM.Servings,
                    PreparationTime = recipeVM.PrepTimeMinutes,
                    CookingTime = recipeVM.CookingTime,
                    Temperature = recipeVM.Temperature,
                    CreationDate = DateTime.Today,
                    Status = RecipeStatus.Draft
                };

                _context.Add(recipe);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryID"] = new SelectList(_context.Categories, "ID", "CategoryName", recipeVM.CategoryID);
            ViewData["OwnerId"] = new SelectList(_context.Users, "Id", "UserName", recipeVM.OwnerID);

            return View(recipeVM);
        }

        // GET: Recipes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipe = await _context.Recipes.FindAsync(id);
            if (recipe == null)
            {
                return NotFound();
            }
            ViewData["CategoryID"] = new SelectList(_context.Categories, "ID", "CategoryName", recipe.CategoryID);
            ViewData["OwnerId"] = new SelectList(_context.Users, "Id", "Id", recipe.OwnerId);
            return View(recipe);
        }

        // POST: Recipes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,RecipeName,CategoryID,OwnerId,Instructions,Tips,Serving,PreparationTime,CookingTime,Temperature,CreationDate,Status")] Recipe recipe)
        {
            if (id != recipe.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(recipe);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RecipeExists(recipe.ID))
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
            ViewData["CategoryID"] = new SelectList(_context.Categories, "ID", "CategoryName", recipe.CategoryID);
            ViewData["OwnerId"] = new SelectList(_context.Users, "Id", "Id", recipe.OwnerId);
            return View(recipe);
        }

        // GET: Recipes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipe = await _context.Recipes
                .Include(r => r.Category)
                .Include(r => r.Owner)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (recipe == null)
            {
                return NotFound();
            }

            return View(recipe);
        }

        // POST: Recipes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var recipe = await _context.Recipes.FindAsync(id);
            if (recipe != null)
            {
                _context.Recipes.Remove(recipe);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RecipeExists(int id)
        {
            return _context.Recipes.Any(e => e.ID == id);
        }
    }
}
