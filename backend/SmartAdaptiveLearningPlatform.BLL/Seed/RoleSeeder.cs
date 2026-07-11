using Microsoft.AspNetCore.Identity;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public static class RoleSeeder
    {
        public static async Task SeedRolesAsync(
            RoleManager<IdentityRole> roleService)
        {
            string[] roles =
            {
                "Student",
                "Instructor",
                "Admin"
            };

            foreach (var role in roles)
            {
                if (!await roleService.RoleExistsAsync(role))
                {
                    await roleService.CreateAsync(
                        new IdentityRole(role));
                }
            }
        }
    }
}