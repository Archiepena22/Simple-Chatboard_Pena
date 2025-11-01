using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace Data
{
	public static class IdentityDataSeeder
	{
		public static async Task SeedAsync(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
		{
			const string adminRole = "Admin";
			if (!await roleManager.RoleExistsAsync(adminRole))
			{
				await roleManager.CreateAsync(new IdentityRole(adminRole));
			}

			var adminUser = await userManager.FindByNameAsync("admin");
			if (adminUser == null)
			{
				adminUser = new IdentityUser
				{
					UserName = "admin",
					Email = "admin@example.com",
					EmailConfirmed = true
				};
				// Meets: 2 uppercase, 3 numbers, 3 symbols
				var password = "AAadmin!@#123";
				await userManager.CreateAsync(adminUser, password);
			}

			if (!await userManager.IsInRoleAsync(adminUser, adminRole))
			{
				await userManager.AddToRoleAsync(adminUser, adminRole);
			}
		}
	}
}


