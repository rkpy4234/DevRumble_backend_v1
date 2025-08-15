using Microsoft.AspNetCore.Identity;

namespace backend.Model
{
	public class User : IdentityUser
	{
		public string? FullName { get; set; } = string.Empty;
		

	}
}
