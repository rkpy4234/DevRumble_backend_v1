using backend.Model;
using Microsoft.AspNetCore.Identity;

namespace backend
{
	public class IdentitySeeder
	{
		public static async Task SeedRolesAndAdminAsync(IServiceProvider services)
		{
			var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
			var userManager = services.GetRequiredService<UserManager<User>>();

			string[] roles = new[] { "Admin", "User", "NoRoles" };

			foreach (var role in roles)
			{
				if (!await roleManager.RoleExistsAsync(role))
					await roleManager.CreateAsync(new IdentityRole(role));
			}

			var adminEmail = "admin@example.com";
			var adminUser = await userManager.FindByEmailAsync(adminEmail);

			if (adminUser == null)
			{
				adminUser = new User
				{
					UserName = adminEmail,
					Email = adminEmail,
					FullName = "Super Admin"
				};

				var result = await userManager.CreateAsync(adminUser, "Admin@123");
				if (result.Succeeded)
				{
					await userManager.AddToRoleAsync(adminUser, "Admin");
				}
			}


		}
	}
}
