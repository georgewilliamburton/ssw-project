using EmailServices;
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
using System.Drawing.Printing;
using System.Linq;
using System.Threading.Tasks;


namespace mvc2025TermProject.Controllers
{
    [Authorize]
    public class RecipesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailSender _emailSender;
        private IWebHostEnvironment _environment;


        public RecipesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IEmailSender emailSender, IWebHostEnvironment environment)
        {
            _context = context;
            _userManager = userManager;
            _emailSender = emailSender;
            _environment = environment;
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
                   .Include(r => r.Images)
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
        [Authorize]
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
                .Include(i => i.Images)
                .FirstOrDefaultAsync(m => m.ID == id);


            if (recipe == null)
            {
                return NotFound();
            }

            var currentUserId = _userManager.GetUserId(User);
            if (currentUserId != recipe.OwnerId)
            {
                return RedirectToAction("Index", "Recipes");
            }

            return View(recipe);
        }

        // POST: Recipes/Details/5 - IMAGAES
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Details(int? id, IFormFile? postedFile, string? altText, bool setAsMain)
        {
            if (id == null)
            {
                return NotFound();
            }

            const int fileSizeLimit = 2097152;
            string type = "";
            bool validFile = false;
            var currentUserEmail = _userManager.GetUserName(User);
            int uploadedFileAmount = _context.RecipeImages.Where(i => i.RecipeID == id && i.OwnerEmail == currentUserEmail).Count();

            if (postedFile != null)
            {
                if (uploadedFileAmount < 7)
                {

                    if (postedFile.Length <= fileSizeLimit)
                    {
                        string fileType = postedFile.ContentType;


                        switch (fileType)
                        {
                            case "image/jpeg":
                                validFile = true;
                                type = "jpg";
                                break;

                            case "image/gif":
                                validFile = true;
                                type = "gif";
                                break;

                            case "image/png":
                                validFile = true;
                                type = "png";
                                break;

                            default:
                                ViewBag.Warn = $"Unsupported filetype";
                                break;
                        }

                        if (validFile)
                        {
                            string path = Path.Combine(this._environment.WebRootPath, "Uploads/TempFiles");
                            if (!Directory.Exists(path))
                            {
                                Directory.CreateDirectory(path);
                            }

                            string fileName = Path.GetFileName(postedFile.FileName);

                            using (FileStream stream = new FileStream(Path.Combine(path, fileName), FileMode.Create))
                            {
                                postedFile.CopyTo(stream);

                                ViewBag.Message = $"{uploadedFileAmount + 1}/7 images uploaded successfully.";
                            }
                        }
                    }
                    else
                    {
                        ViewBag.Warn = $"File exceeds maximum upload size of {fileSizeLimit / 1000000} MB";
                    }
                }
                else
                {
                    ViewBag.Warn = $"File upload maximum reached";
                }
            }
            else
            {
                ViewBag.Warn = $"Please choose a file";
            }

            if (postedFile != null && validFile)
            {
                if (setAsMain)
                {
                    var existingMain = await _context.RecipeImages
                        .Where(img => img.RecipeID == id && img.IsMainImage == true)
                        .ToListAsync();

                    foreach (var img in existingMain)
                    {
                        img.IsMainImage = false;
                    }
                    ViewBag.Warn = "New Recipe Profile Picture Has Been Added (Pending Approval)\n";
                    
                }

                var imageData = new RecipeImage
                {
                    FileName = postedFile.FileName,
                    FilePath = $"/Uploads/TempFiles/{postedFile.FileName}",
                    FileType = postedFile.ContentType,
                    FileSize = (int)postedFile.Length,
                    Description = $"A {type} file, {(int)postedFile.Length} KB, uploaded on {DateTime.Now} by user {currentUserEmail} associated with Recipe ID {id}.",
                    AltText = altText,
                    RecipeID = id,
                    UploadDateTime = DateTime.Now,
                    ImageStatus = ImageStatus.Pending,
                    OwnerEmail = currentUserEmail,
                    IsMainImage = setAsMain
                };

                _context.Add(imageData);
                await _context.SaveChangesAsync();
            }

            var recipe = await _context.Recipes
                .Include(r => r.Category)
                .Include(r => r.Owner)
                .Include(r => r.Ingredients!)
                .ThenInclude(ri => ri.Ingredient)
                .Include(i => i.Images)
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
                .Include(r => r.Images)
                .Include(r => r.Ingredients!)
                .ThenInclude(ri => ri.Ingredient)
                .FirstOrDefaultAsync(m => m.ID == id);
            var currentUserId = _userManager.GetUserId(User);

            if (recipe == null)
            {
                return NotFound();
            }

            if (currentUserId != recipe.OwnerId && recipe.Status != RecipeStatus.Public)
            {
                return RedirectToAction("Index", "Recipes");
            }

            return View(recipe);
        }
        // GET: Recipes/Print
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
                .Include (r => r.Images)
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
        public IActionResult Create()
        {
            RecipeAddEditViewModel recipeAddEditVM = new RecipeAddEditViewModel
            {
                IngredientList =

                _context.Ingredients

                    .Select(i => new IngredientSelectionViewModel
                    {
                        IngredientID = i.ID,
                        IngredientName = i.ApprovedIngredientName ?? i.PendingIngredientName + " (Pending Ingredient)"
                    }
                    )
                    .OrderBy(i => i.IngredientName)
                    .ToList(),

            };

            //ViewData["CurrentFilter"] = searchString;
            //if (!String.IsNullOrEmpty(searchString))
            //{
            //    recipeAddEditVM.IngredientList = recipeAddEditVM.IngredientList.Where(sl =>
            //        sl.IngredientName.Contains(searchString)).ToList();
            //}

            var categories = _context.Categories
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
               .ToList();


            ViewData["CurrentDate"] = DateTime.Now.ToString("MMMM dd, yyyy");
            ViewData["CategoryID"] = new SelectList(categories, "ID", "DisplayCategoryName");

            return View(recipeAddEditVM);
        }

        // POST: Recipes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // Ensure your bind string matches your ViewModel fields
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RecipeName,CategoryID,Instructions,Tips,Servings,PrepTimeMinutes,CookTimeMinutes,Temperature,IngredientList")] RecipeAddEditViewModel recipeAddEditVM)
        {
            if (ModelState.IsValid)
            {
                Recipe newRecipe = new Recipe
                {
                    RecipeName = recipeAddEditVM.RecipeName,
                    CategoryID = recipeAddEditVM.CategoryID,
                    Instructions = recipeAddEditVM.Instructions,
                    Tips = recipeAddEditVM.Tips,
                    Serving = recipeAddEditVM.Servings,
                    PreparationTime = recipeAddEditVM.PrepTimeMinutes,
                    CookingTime = recipeAddEditVM.CookTimeMinutes,
                    Temperature = recipeAddEditVM.Temperature,

                    OwnerId = _userManager.GetUserId(User),
                    CreationDate = DateTime.Now,
                    Status = RecipeStatus.Draft,
                    Ingredients = new List<RecipeIngredient>()
                };

                List<IngredientSelectionViewModel> selectedIngredients =
                    recipeAddEditVM.IngredientList
                        .Where(i => i.IsSelected)
                        .ToList();

                foreach (var ingredient in selectedIngredients)
                {
                    newRecipe.Ingredients.Add(new RecipeIngredient
                    {
                        IngredientID = ingredient.IngredientID,
                        Amount = ingredient.Amount,
                        Unit = ingredient.Unit
                    });
                }

                _context.Add(newRecipe);
                await _context.SaveChangesAsync();
                //return RedirectToAction("Details", "Recipes", new { newRecipe.ID });
                return RedirectToAction("RecipeIndexDetails", "Recipes", new { newRecipe.ID });
            }

            var categories = _context.Categories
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
               .ToList();


            ViewData["CurrentDate"] = DateTime.Now.ToString("MMMM dd, yyyy");
            ViewData["CategoryID"] = new SelectList(categories, "ID", "DisplayCategoryName");
            return View(recipeAddEditVM);
        }

        // GET: Recipes/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Recipe? existingRecipe = await _context.Recipes
                .Include(r => r.Ingredients)
                .ThenInclude(ri => ri.Ingredient)
                .FirstOrDefaultAsync(r => r.ID == id);

            if (existingRecipe == null)
            {
                return NotFound();
            }

            var currentUserId = _userManager.GetUserId(User);
            if (currentUserId != existingRecipe.OwnerId)
            {
                return RedirectToAction("Index", "Recipes");
            }


            List<int?> assignedIngredients = existingRecipe.Ingredients.Select(ri => ri.IngredientID).ToList();

            List<RecipeIngredient> recipeIngredients = _context.RecipeIngredients.ToList();

            List<Ingredient> allIngredients = _context.Ingredients.ToList();

            RecipeAddEditViewModel recipeAddEditVM = new RecipeAddEditViewModel
            {
                RecipeID = existingRecipe.ID,
                RecipeName = existingRecipe.RecipeName,
                CategoryID = existingRecipe.CategoryID,
                Instructions = existingRecipe.Instructions,
                Tips = existingRecipe.Tips,
                Servings = existingRecipe.Serving,
                PrepTimeMinutes = existingRecipe.PreparationTime,
                CookTimeMinutes = existingRecipe.CookingTime,
                Temperature = existingRecipe.Temperature,
                Status = existingRecipe.Status,
                IngredientList = new List<IngredientSelectionViewModel>()
            };

            foreach (Ingredient ingredient in allIngredients)
            {
                IngredientSelectionViewModel ingredientSelectionVM = new IngredientSelectionViewModel
                {
                    IngredientID = ingredient.ID,
                    IngredientName = ingredient.ApprovedIngredientName ?? ingredient.PendingIngredientName + " (Pending Ingredient)",
                    IsSelected = false
                };

                foreach (RecipeIngredient recipeIngredient in recipeIngredients)
                {
                    if (recipeIngredient.RecipeID == id && recipeIngredient.IngredientID == ingredient.ID)
                    {
                        ingredientSelectionVM.IsSelected = true;
                        ingredientSelectionVM.Amount = recipeIngredient.Amount;
                        ingredientSelectionVM.Unit = recipeIngredient.Unit;
                        break;
                    }
                }

                recipeAddEditVM.IngredientList.Add(ingredientSelectionVM);
            }

            recipeAddEditVM.IngredientList = recipeAddEditVM.IngredientList
            .OrderBy(i => i.IngredientName)
            .ToList();

            var categories = _context.Categories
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
               .ToList();


            bool hasApprovedImage = _context.RecipeImages
            .Any(img => img.RecipeID == id && img.ImageStatus == ImageStatus.Approved);
            ViewData["HasApprovedImage"] = hasApprovedImage;

            ViewData["RecipeStatus"] = new SelectList(Enum.GetNames(typeof(RecipeStatus)));
            ViewData["CategoryID"] = new SelectList(categories, "ID", "DisplayCategoryName");

            return View(recipeAddEditVM);
        }

        // POST: Recipes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? id, [Bind("RecipeID,RecipeName,CategoryID,Instructions,Tips,Servings,PrepTimeMinutes,CookTimeMinutes,Temperature,Status,IngredientList")] RecipeAddEditViewModel recipeAddEditVM)
        {
            if (id != recipeAddEditVM.RecipeID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {

                //try
                //{
                //    Recipe? existingRecipe = new Recipe
                //    {
                //        ID = (int)recipeAddEditVM.RecipeID,
                //        RecipeName = recipeAddEditVM.RecipeName,
                //        CategoryID = recipeAddEditVM.CategoryID,
                //        Instructions = recipeAddEditVM.Instructions,
                //        Tips = recipeAddEditVM.Tips,
                //        Serving = recipeAddEditVM.Servings,
                //        PreparationTime = recipeAddEditVM.PrepTimeMinutes,
                //        CookingTime = recipeAddEditVM.CookTimeMinutes,
                //        Temperature = recipeAddEditVM.Temperature
                //    };

                //    _context.Attach(existingRecipe)
                //        .Collection(r => r.Ingredients).Load();

                //    List<int?> deletions =
                //        existingRecipe.Ingredients
                //        .Select(ri => ri.IngredientID)
                //        .Except(
                //            recipeAddEditVM.IngredientList
                //            .Where(il => il.IsSelected)
                //            .Select(il => il.IngredientID)
                //        )
                //        .Distinct()
                //        .ToList();

                //    List<int?> additions =
                //        recipeAddEditVM.IngredientList
                //        .Where(il => il.IsSelected)
                //        .Select(il => il.IngredientID)
                //        .ToList()
                //        .Except(
                //            existingRecipe.Ingredients
                //            .Select(ri => ri.IngredientID)
                //        )
                //        .Distinct()
                //        .ToList();

                //    foreach (int? deletion in deletions)
                //    {
                //        existingRecipe.Ingredients.Remove(_context.Find(deletion));
                //    }                    

                //    foreach (int? addition in additions)
                //    {
                //        existingRecipe.Ingredients.Remove(_context.Add(addition));
                //    }

                //    _context.Update(existingRecipe);
                //    await _context.SaveChangesAsync();
                //}
                //catch (DbUpdateConcurrencyException)
                //{
                //    if (!RecipeExists(recipeAddEditVM.RecipeID))
                //    {
                //        return NotFound();
                //    }
                //    else
                //    {
                //        throw;
                //    }
                //}
                //return RedirectToAction(nameof(Index));

                Recipe? existingRecipe = await _context.Recipes
                .Include(r => r.Ingredients)
                .FirstOrDefaultAsync(r => r.ID == id);

                if (existingRecipe == null)
                {
                    return NotFound();
                }

                existingRecipe.RecipeName = recipeAddEditVM.RecipeName;
                existingRecipe.CategoryID = recipeAddEditVM.CategoryID;
                existingRecipe.Instructions = recipeAddEditVM.Instructions;
                existingRecipe.Tips = recipeAddEditVM.Tips;
                existingRecipe.Serving = recipeAddEditVM.Servings;
                existingRecipe.PreparationTime = recipeAddEditVM.PrepTimeMinutes;
                existingRecipe.CookingTime = recipeAddEditVM.CookTimeMinutes;
                existingRecipe.Temperature = recipeAddEditVM.Temperature;
                existingRecipe.Status = recipeAddEditVM.Status;
                existingRecipe.Ingredients = new List<RecipeIngredient>();

                foreach (var ingredient in recipeAddEditVM.IngredientList)
                {
                    if (ingredient.IsSelected)
                    {
                        existingRecipe.Ingredients.Add(new RecipeIngredient
                        {
                            RecipeID = existingRecipe.ID,
                            IngredientID = ingredient.IngredientID,
                            Amount = ingredient.Amount,
                            Unit = ingredient.Unit
                        });
                    }
                }

                await _context.SaveChangesAsync();
                return RedirectToAction("Details", new { id = existingRecipe.ID });
            }

            var categories = _context.Categories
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
                   .ToList();
            ViewData["RecipeStatus"] = Enum.GetNames(typeof(RecipeStatus));
            ViewData["CategoryID"] = new SelectList(categories, "ID", "DisplayCategoryName");

            return View(recipeAddEditVM);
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
                .Include(i => i.Images)
                .Include(r => r.Ingredients!)
                    .ThenInclude(ri => ri.Ingredient)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (recipe == null)
            {
                return NotFound();
            }

            var currentUserId = _userManager.GetUserId(User);
            if (currentUserId != recipe.OwnerId)
            {
                return RedirectToAction("Index", "Recipes");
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

        private bool RecipeExists(int? id)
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
