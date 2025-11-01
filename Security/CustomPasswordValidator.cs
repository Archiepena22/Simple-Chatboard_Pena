using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace Security
{
	public class CustomPasswordValidator : IPasswordValidator<IdentityUser>
	{
		public Task<IdentityResult> ValidateAsync(UserManager<IdentityUser> manager, IdentityUser user, string? password)
		{
			if (string.IsNullOrEmpty(password))
			{
				return Task.FromResult(IdentityResult.Failed(new IdentityError
				{
					Code = "PasswordNull",
					Description = "Password cannot be empty."
				}));
			}

			int uppercaseCount = password.Count(char.IsUpper);
			int digitCount = password.Count(char.IsDigit);
			int symbolCount = password.Count(c => !char.IsLetterOrDigit(c));

			if (uppercaseCount < 2 || digitCount < 3 || symbolCount < 3)
			{
				return Task.FromResult(IdentityResult.Failed(new IdentityError
				{
					Code = "PasswordPolicy",
					Description = "Password must contain at least 2 uppercase letters, 3 numbers, and 3 symbols."
				}));
			}

			return Task.FromResult(IdentityResult.Success);
		}
	}
}


