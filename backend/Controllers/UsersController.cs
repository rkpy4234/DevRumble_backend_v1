using backend.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;


namespace backend.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	[Authorize(Roles = "Admin")]
	public class UsersController : ControllerBase
	{
		private readonly UserManager<User> _userManager;
		private readonly RoleManager<IdentityRole> _roleManager;

		public UsersController(UserManager<User> userManager, RoleManager<IdentityRole> roleManager)
		{
			_userManager = userManager;
			_roleManager = roleManager;

		}

		[HttpGet]
		public async Task<IActionResult> GetAllUsers()
		{
			var users = _userManager.Users.ToList();

			var userList = new List<object>();

			foreach (var user in users)
			{
				var roles = await _userManager.GetRolesAsync(user);

				userList.Add(new
				{
					user.Id,
					user.FullName,
					user.Email,
					Roles = roles
				});
			}

			return Ok(userList);
		}
		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteUser(string id)
		{
			var user = await _userManager.FindByIdAsync(id);
			if (user == null)
				return NotFound("User not found");

			var result = await _userManager.DeleteAsync(user);
			if (!result.Succeeded)
				return BadRequest(result.Errors);

			return Ok("User deleted successfully");
		}

		[HttpPut("role/{id}")]
		public async Task<IActionResult> UpdateUserRole(string id, [FromBody] string newRole)
		{
			var user = await _userManager.FindByIdAsync(id);
			if (user == null)
				return NotFound("User not found");

			if (!await _roleManager.RoleExistsAsync(newRole))
				return BadRequest("Role does not exist");

			var currentRoles = await _userManager.GetRolesAsync(user);
			var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
			if (!removeResult.Succeeded)
				return BadRequest(removeResult.Errors);

			var addResult = await _userManager.AddToRoleAsync(user, newRole);
			if (!addResult.Succeeded)
				return BadRequest(addResult.Errors);

			return Ok($"User role updated to {newRole}");
		}




	
	}

}
