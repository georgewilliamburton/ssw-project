using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using mvc2025TermProject.Data;
using mvc2025TermProject.Models;

namespace mvc2025TermProject.Controllers
{
    public class RecipeImageController : Controller
    {

        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private IWebHostEnvironment _environment;

        public RecipeImageController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IWebHostEnvironment environment)
        {
            _context = context;
            _userManager = userManager;
            _environment = environment;

        }


        // GET: RecipeImage/Index
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Index()
        {
            var currentUserId = _userManager.GetUserId(User);

            var recipes = await _context.Recipes
                .Where(r => r.OwnerId == currentUserId && r.Status == RecipeStatus.Draft)
                //.Where(r => r.OwnerId == currentUserId)
                .OrderBy(r => r.RecipeName)
                .ToListAsync();

            ViewData["RecipeId"] = new SelectList(recipes, "ID", "RecipeName");

            return View();
        }

        // POST: RecipeImage/Index
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(int? id, IFormFile? postedFile, string? altText, bool setAsMain)
        {
            if (id == null)
            {
                ViewBag.Warn = "Please select a recipe.";

                var UserId = _userManager.GetUserId(User);
                var recipeReload = await _context.Recipes
                    .Where(r => r.OwnerId == UserId && r.Status == RecipeStatus.Draft)
                    //.Where(r => r.OwnerId == UserId)
                    .OrderBy(r => r.RecipeName)
                    .ToListAsync();
                ViewData["RecipeId"] = new SelectList(recipeReload, "ID", "RecipeName");

                return View();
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
                                ViewBag.Warn = "Unsupported filetype";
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

                                ViewBag.Message = $"{uploadedFileAmount + 1}/7 images uploaded successfully. ";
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
                    ViewBag.Message += "New Recipe Profile Picture Has Been Added (Pending Approval)";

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

            var currentUserId = _userManager.GetUserId(User);

            var recipes = await _context.Recipes
                .Where(r => r.OwnerId == currentUserId && r.Status == RecipeStatus.Draft)
                //.Where(r => r.OwnerId == currentUserId)
                .OrderBy(r => r.RecipeName)
                .ToListAsync();

            ViewData["RecipeId"] = new SelectList(recipes, "ID", "RecipeName");

            return View(); 
        }
    }
}
