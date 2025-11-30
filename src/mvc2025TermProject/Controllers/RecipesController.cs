using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic;
using mvc2025TermProject.Data;
using mvc2025TermProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmailServices;


namespace mvc2025TermProject.Controllers
{
    [Authorize]
    public class RecipesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailSender _emailSender;


        public RecipesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IEmailSender emailSender)
        {
            _context = context;
            _userManager = userManager;
            _emailSender = emailSender;

        }

        // GET: Recipes
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Index(string? sortOrder, string? dateFilter, string? searchString, int? categoryId, int? pageNumber)
        {
            int pageSize = categoryId.HasValue ? 10 : 5;

            var currentUserId = _userManager.GetUserId(User);

            ViewData["CurrentUserId"] = currentUserId;

            ViewData["NameSortParam"] = String.IsNullOrEmpty(sortOrder) ? "name_desc" : null;
            ViewData["DateSortParam"] = (sortOrder == "date") ? "date_desc" : "date";
            ViewData["CategorySortParam"] = (sortOrder == "category") ? "category_desc" : "category";
            ViewData["CurrentSort"] = sortOrder;

            ViewData["CurrentSearch"] = searchString;
            ViewData["CurrentCategory"] = categoryId;
            ViewData["CurrentDateFilter"] = dateFilter;

            var recipeList = _context.Recipes
                   .Include(r => r.Category)
                   .Include(r => r.Owner)
                   .Include(r => r.Ingredients!)
                       .ThenInclude(ri => ri.Ingredient)     
                   .Where(r => (r.OwnerId == currentUserId || r.Status == RecipeStatus.Public));

            ViewData["Date"] = DateTime.Now.ToString("MMMM dd, yyyy");

            // Keyword search: match recipe name OR ingredient approved name

            if (!(String.IsNullOrEmpty(searchString) || String.IsNullOrWhiteSpace(searchString)))
            {
                recipeList = recipeList.Where(sl =>

                    sl.RecipeName!.Contains(searchString) || 
                    sl.Ingredients!.Any(sli =>
                        sli.Ingredient != null &&
                        sli.Ingredient!.ApprovedIngredientName!.Contains(searchString))
                );
            }

            // Category Filter
            if (categoryId.HasValue)
            {
                    recipeList = recipeList.Where(r => 
                        r.CategoryID == categoryId.Value);
            }

            // Date filter: exact day
            if (!String.IsNullOrWhiteSpace(dateFilter))
            {
                if(DateTime.TryParse(dateFilter, out var parsedDate))
                {
                    var dateOnly = parsedDate.Date;
                    recipeList = recipeList.Where(r => r.CreationDate == dateOnly);
                }
            }

            switch (sortOrder)
            {
                case "date":
                    recipeList = recipeList.OrderBy(sl => sl.CreationDate);
                    break;

                case "date_desc":
                    recipeList = recipeList.OrderByDescending(sl => sl.CreationDate);
                    break;

                case "name_desc":
                    recipeList = recipeList.OrderByDescending(sl => sl.RecipeName);                    
                    break;

                case "category":

                    recipeList = recipeList.OrderBy(sl => sl.Category!.ApprovedCategoryName);
                    break;

                case "category_desc":
                    recipeList = recipeList.OrderByDescending(sl => sl.Category!.ApprovedCategoryName);
                    break;

                default:
                    recipeList = recipeList.OrderBy(sl => sl.RecipeName);
                    break;
            }

            var categories = await _context.Categories
                .Where(c => c.ApprovedCategoryName != null)
                .Select(c => new
                {
                    c.ID,
                    DisplayName = c.ApprovedCategoryName
                })
                .OrderBy(c => c.DisplayName)
                .ToListAsync();

            ViewData["Categories"] = new SelectList(categories, "ID", "DisplayName", categoryId);

            if (pageNumber == null)
            {
                pageNumber = 1; 

            }

            return View(await PaginatedList<Recipe>.CreateAsync(recipeList, (int)pageNumber, pageSize));
        }

        // GET: Recipes/Details/5
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipe = await _context.Recipes
                .Include(r => r.Category)
                .Include(r => r.Owner)
                .Include(r => r.Ingredients!)
                .ThenInclude(ri => ri.Ingredient)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (recipe == null)
            {
                return NotFound();
            }

            return View(recipe);
        }

        // GET: Recipe/RecipeIndexDetails/5
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> RecipeIndexDetails(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipe = await _context.Recipes
                .Include(r => r.Category)
                .Include(r => r.Owner)
                .Include(r => r.Ingredients!)
                .ThenInclude(ri => ri.Ingredient)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (recipe == null)
            {
                return NotFound();
            }

            return View(recipe);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Print(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipe = await _context.Recipes
                .Include(r => r.Category)
                .Include(r => r.Owner)
                .Include(r => r.Ingredients!)
                .ThenInclude(ri => ri.Ingredient)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (recipe == null)
            {
                return NotFound();
            }

            return View(recipe);
        }

        // GET: Recipes/Share
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Share(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipe = await _context.Recipes
                .Include(r => r.Owner)
                .FirstOrDefaultAsync(r => r.ID == id);

            if (recipe == null) return NotFound();

            var vm = new RecipeShareViewModel
            {
                RecipeID = recipe.ID,
                Subject = $"Check out this recipe: {recipe.RecipeName}",
                Message = $"I thought you might like this recipe: " +
                          $"{recipe.RecipeName}. View it here: " +
                          $"{Url.Action("RecipeIndexDetails", "Recipes", new { id = recipe.ID })}"
            };

            var currentUserId = _userManager.GetUserId(User);
            //if (recipe.Status != RecipeStatus.Public || recipe.Status != RecipeStatus.Unlisted)
            if (recipe.Status != RecipeStatus.Public && recipe.OwnerId != currentUserId)
            {
                return Forbid();
            }

            return View(vm);
        }

        // POST: Recipes/Share
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // Ensure your bind string matches your ViewModel fields
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Share(RecipeShareViewModel shareVM)
        {
            var recipe = await _context.Recipes
                .FirstOrDefaultAsync(r => r.ID == shareVM.RecipeID);

            if (recipe == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var currentUserId = _userManager.GetUserId(User);
                if (recipe.Status != RecipeStatus.Public && recipe.OwnerId != currentUserId)
                {
                    return Forbid();
                }

                var email = new string[] { shareVM.Email };
                var subject = string.IsNullOrWhiteSpace(shareVM.Subject) ? $"Recipe: {recipe.RecipeName}" : shareVM.Subject;
                //var message = string.IsNullOrEmpty(shareVM.Message) ? $"Recipe: {recipe.RecipeName}" : shareVM.Message;
                var message = $"{(string.IsNullOrWhiteSpace(shareVM.Message) ? "A recipe has been shared with you." : shareVM.Message)}\n";
                message += $"\nView the recipe: {Url.Action("RecipeIndexDetails", "Recipes", new { id = recipe.ID }, Request.Scheme)}";

                var shareEmailMessage = new EmailMessage(email, subject, message);

                _emailSender.SendEmail(shareEmailMessage);

                TempData["Share"] = $"Recipe shared to {shareVM.Email}.";

                return RedirectToAction("RecipeIndexDetails", "Recipes", new { id = recipe.ID });
            }
            return View(shareVM);
        }

        // GET: Recipes/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {

            var categories = await _context.Categories
               .Include(c => c.Owner)
               .Select(c => new CategoryIndexViewModel
               {
                   ID = c.ID,
                   DisplayCategoryName = c.ApprovedCategoryName ?? c.PendingCategoryName + " (Pending Category)",
                   DisplayDescription = CategoriesController.GetCategoryDescription(c),
                   Status = CategoriesController.GetCategoryStatus(c),
                   OwnerID = c.Owner != null ? c.Owner.UserName : "Unknown"
               })
               .OrderBy(c => c.DisplayCategoryName)
               .ToListAsync();

            ViewData["CurrentDate"] = DateTime.Now.ToString("d");
            ViewData["CategoryID"] = new SelectList(categories, "ID", "DisplayCategoryName");

            return View();
        }

        // POST: Recipes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // Ensure your bind string matches your ViewModel fields
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RecipeName,CategoryID,Instructions,Tips,Servings,PrepTimeMinutes,CookingTime,Temperature")] RecipeCreateViewModel recipeVM)
        {
            var categories = await _context.Categories
               .Include(c => c.Owner)
               .Select(c => new CategoryIndexViewModel
               {
                   ID = c.ID,
                   DisplayCategoryName = c.ApprovedCategoryName ?? c.PendingCategoryName + " (Pending Category)",
                   DisplayDescription = CategoriesController.GetCategoryDescription(c),
                   Status = CategoriesController.GetCategoryStatus(c),
                   OwnerID = c.Owner != null ? c.Owner.UserName : "Unknown"
               })
               .OrderBy(c => c.DisplayCategoryName)
               .ToListAsync();

            if (ModelState.IsValid)
            {
                if (RecipeExists(recipeVM.RecipeName))
                {
                    ModelState.AddModelError("RecipeName", $"The Recipe Name {recipeVM.RecipeName} already exists");
                    ViewData["CategoryID"] = new SelectList(categories, "ID", "DisplayCategoryName");
                    return View(recipeVM);
                }

                var currentUserId = _userManager.GetUserId(User);

                Recipe recipe = new Recipe
                {
                    RecipeName = recipeVM.RecipeName,
                    CategoryID = recipeVM.CategoryID,
                    Instructions = recipeVM.Instructions,
                    Tips = recipeVM.Tips,
                    Serving = recipeVM.Servings,
                    PreparationTime = recipeVM.PrepTimeMinutes,
                    CookingTime = recipeVM.CookTimeMinutes,
                    Temperature = recipeVM.Temperature,

                    OwnerId = currentUserId,
                    CreationDate = DateTime.Now,
                    Status = RecipeStatus.Draft
                };

                //var welcomeMessage =
                //    new EmailMessage(new string[] { "admin@teamstarbright.ca" },
                //    "New Recipe Created",
                //    $"The following recipe has been created: {recipeVM.RecipeName}");

                //_emailSender.SendEmail(welcomeMessage);

                _context.Add(recipe);
                await _context.SaveChangesAsync();

                return RedirectToAction("Create", "RecipeIngredients", new { id = recipe.ID });
            }
            ViewData["CategoryID"] = new SelectList(categories, "ID", "DisplayCategoryName");
            //ViewData["OwnerId"] = new SelectList(_context.Users, "Id", "UserName", recipeVM.OwnerID);
            return View(recipeVM);
        }

        // GET: Recipes/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var currentUserId = _userManager.GetUserId(User);

            var recipe = await _context.Recipes
                .Include(r => r.Category)
                .Include(r => r.Owner)
                .Include(r => r.Ingredients!)
                .ThenInclude(ri => ri.Ingredient)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (recipe == null)
            {
                return NotFound();
            }

            var categories = await _context.Categories
               .Include(c => c.Owner)
               .Select(c => new CategoryIndexViewModel
               {
                   ID = c.ID,
                   DisplayCategoryName = c.ApprovedCategoryName ?? c.PendingCategoryName + " (Pending Category)",
                   DisplayDescription = CategoriesController.GetCategoryDescription(c),
                   Status = CategoriesController.GetCategoryStatus(c),
                   OwnerID = c.Owner != null ? c.Owner.UserName : "Unknown"
               })
               .OrderBy(c => c.DisplayCategoryName)
               .ToListAsync();

            RecipeEditViewModel recipeEditVM = new RecipeEditViewModel
            {
                RecipeID = recipe.ID,
                RecipeName = recipe.RecipeName,
                CategoryID = recipe.CategoryID,
                Instructions = recipe.Instructions,
                Tips = recipe.Tips,
                Serving = recipe.Serving,
                PreparationTime = recipe.PreparationTime,
                CookingTime = recipe.CookingTime,
                Temperature = recipe.Temperature,
                Ingredients = recipe.Ingredients,
                OwnerID = currentUserId,
                RecipeStatus = RecipeStatus.Draft

            };

            ViewData["CategoryID"] = new SelectList(categories, "ID", "DisplayCategoryName");

            return View(recipeEditVM);
        }

        // POST: Recipes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RecipeID,RecipeName,CategoryID,Instructions,Tips,Serving,PreparationTime,CookingTime,Temperature, OwnerID, RecipeStatus")] RecipeEditViewModel recipeEditVM)
        {
            if (!RecipeNameAndIDExists(recipeEditVM.RecipeName, recipeEditVM.RecipeID))
            {

                if (id != recipeEditVM.RecipeID)
                {
                    return NotFound();

                }

                var recipe = await _context.Recipes.FindAsync(id);

                if (recipe == null)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    try
                    {
                        var currentUserId = _userManager.GetUserId(User);

                        recipe.RecipeName = recipeEditVM.RecipeName;
                        recipe.CategoryID = recipeEditVM.CategoryID;
                        recipe.Instructions = recipeEditVM.Instructions;
                        recipe.Tips = recipeEditVM.Tips;
                        recipe.Serving = recipeEditVM.Serving;
                        recipe.PreparationTime = recipeEditVM.PreparationTime;
                        recipe.CookingTime = recipeEditVM.CookingTime;
                        recipe.Temperature = recipeEditVM.Temperature;
                        recipe.OwnerId = currentUserId;
                        recipe.Status = RecipeStatus.Draft;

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
                    return RedirectToAction("Details", "Recipes", new {recipe.ID});
                }
            }
            else
            {
                ModelState.AddModelError("RecipeName", $"The Recipe Name {recipeEditVM.RecipeName} already exists");
            }

            var categories = await _context.Categories
               .Include(c => c.Owner)
               .Select(c => new CategoryIndexViewModel
               {
                   ID = c.ID,
                   DisplayCategoryName = c.ApprovedCategoryName ?? c.PendingCategoryName + " (Pending Category)",
                   DisplayDescription = CategoriesController.GetCategoryDescription(c),
                   Status = CategoriesController.GetCategoryStatus(c),
                   OwnerID = c.Owner != null ? c.Owner.UserName : "Unknown"
               })
               .OrderBy(c => c.DisplayCategoryName)
               .ToListAsync();

            var ingredients = await _context.Recipes
                .Include(r => r.Category)
                .Include(r => r.Owner)
                .Include(r => r.Ingredients!)
                .ThenInclude(ri => ri.Ingredient)
                .FirstOrDefaultAsync(m => m.ID == id);

            recipeEditVM.Ingredients = ingredients!.Ingredients;

            ViewData["CategoryID"] = new SelectList(categories, "ID", "DisplayCategoryName"); 
            return View(recipeEditVM);
        }

        // GET: Recipes/Delete/5
        [HttpGet]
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
        private bool RecipeExists(string? recipeName)
        {
            return _context.Recipes.Any(e => e.RecipeName == recipeName);
        }

        private bool RecipeNameAndIDExists(string? recipeName, int? recipeID)
        {
            return _context.Recipes.Any(e => e.RecipeName == recipeName && e.ID != recipeID);
        }
    }
}
