using Microsoft.AspNetCore.Identity;
using mvc2025TermProject.Models;

namespace mvc2025TermProject.Data
{
    public enum Roles
    {
        Administrator,
        NormalUser,
        RecipeOwner,
        Guest
    }

    public static class ContextSeed
    {
        public async static Task SeedRolesAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            await roleManager.CreateAsync(new IdentityRole(Roles.Administrator.ToString()));
            await roleManager.CreateAsync(new IdentityRole(Roles.NormalUser.ToString()));
            await roleManager.CreateAsync(new IdentityRole(Roles.RecipeOwner.ToString()));
            await roleManager.CreateAsync(new IdentityRole(Roles.Guest.ToString()));

            return;
        }
    }
}
