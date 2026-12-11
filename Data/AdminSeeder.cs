using Microsoft.AspNetCore.Identity;

namespace VeterinerKlinigi.Data
{
    public static class AdminSeeder
    {
        public static async Task SeedAdminAsync(
            IServiceProvider serviceProvider)
        {
            var environment = serviceProvider
                .GetRequiredService<IWebHostEnvironment>();

            if (!environment.IsDevelopment())
                return;

            var configuration = serviceProvider
                .GetRequiredService<IConfiguration>();

            var userManager = serviceProvider
                .GetRequiredService<UserManager<IdentityUser>>();

            var email = configuration["Admin:Email"];
            var password = configuration["Admin:Password"];

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
                return;

            var existingUser =
                await userManager.FindByEmailAsync(email);

            if (existingUser != null)
            {
                if (!await userManager.IsInRoleAsync(
                    existingUser, "Admin"))
                {
                    throw new InvalidOperationException(
                        "Bu e-posta başka bir kullanıcıya ait.");
                }

                return;
            }

            var admin = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            admin.PasswordHash = userManager.PasswordHasher
                .HashPassword(admin, password);

            var result = await userManager.CreateAsync(admin);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    "Admin hesabı oluşturulamadı.");
            }

            var roleResult = await userManager
                .AddToRoleAsync(admin, "Admin");

            if (!roleResult.Succeeded)
            {
                await userManager.DeleteAsync(admin);

                throw new InvalidOperationException(
                    "Admin rolü atanamadı.");
            }
        }
    }
}