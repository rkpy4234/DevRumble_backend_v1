using backend.Model;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace backend.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class AuthController : Controller
	{
		private readonly UserManager<User> _userManager;
		private readonly RoleManager<IdentityRole> _roleManager;
		private readonly IConfiguration _configuration;

		public AuthController(UserManager<User> userManager, RoleManager<IdentityRole> roleManager, IConfiguration configuration)
		{
			_userManager = userManager;
			_roleManager = roleManager;
			_configuration = configuration;
		}
		[HttpPost("register")]

		public async Task<IActionResult> Register([FromBody] RegisterDto model)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			// Check if phone number already exists
			var existingUser = await _userManager.Users
				.FirstOrDefaultAsync(u => u.PhoneNumber == model.PhoneNumber);

			if (existingUser != null)
				return BadRequest(new { message = "Phone number is already in use." });

			var user = new User
			{
				UserName = model.Email,
				PhoneNumber = model.PhoneNumber,
				Email = model.Email,
				FullName = model.FullName
			};

			var result = await _userManager.CreateAsync(user, model.Password);

			if (!result.Succeeded)
				return BadRequest(result.Errors);

			try
			{
				// Ensure role exists before assigning
				// (Requires injecting RoleManager<IdentityRole> in constructor)
				if (!await _roleManager.RoleExistsAsync("User"))
				{
					await _roleManager.CreateAsync(new IdentityRole("User"));
				}

				await _userManager.AddToRoleAsync(user, "User");
			}
			catch (Exception ex)
			{
				// User created, but role assignment failed
				return Ok(new { message = "User created, but role assignment failed.", error = ex.Message });
			}

			return Ok(new { message = "User created successfully!" });
		}
		[HttpPost("login")]
		public async Task<IActionResult> Login([FromBody] LoginDto model)
		{
			var user = await _userManager.FindByEmailAsync(model.Email);
			if (user == null || !await _userManager.CheckPasswordAsync(user, model.Password))
				return Unauthorized(new { message = "Invalid email or password" });

			var authClaims = new List<Claim>
	{
		new Claim(ClaimTypes.Name, user.UserName ?? ""),
		new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
	};

			var userRoles = await _userManager.GetRolesAsync(user);

			foreach (var role in userRoles)
			{
				authClaims.Add(new Claim(ClaimTypes.Role, role));
			}

			// Sign token
			var authSigningKey = new SymmetricSecurityKey(
				Encoding.UTF8.GetBytes(_configuration["JWT:Secret"]!)
			);

			var token = new JwtSecurityToken(
				issuer: _configuration["JWT:ValidIssuer"],
				audience: _configuration["JWT:ValidAudience"],
				expires: DateTime.UtcNow.AddHours(1),
				claims: authClaims,
				signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
			);

			return Ok(new
			{
				token = new JwtSecurityTokenHandler().WriteToken(token),
				expiration = token.ValidTo
			});
		}


		[HttpPost("google")]  //google login 
		public async Task<IActionResult> GoogleLogin([FromBody] GoogleTokenDto model)
		{
			var payload = await GoogleJsonWebSignature.ValidateAsync(model.IdToken);
			var user = await _userManager.FindByEmailAsync(payload.Email);

			if (user == null)
			{
				user = new User
				{
					UserName = payload.Email,
					Email = payload.Email,
					FullName = payload.Name
				};
				await _userManager.CreateAsync(user);
				await _userManager.AddToRoleAsync(user, "User"); // default role
			}

			// Create JWT
			var authClaims = new List<Claim>
	{
		new Claim(ClaimTypes.Name, user.UserName),
		new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
	};

			var roles = await _userManager.GetRolesAsync(user);
			foreach (var role in roles)
			{
				authClaims.Add(new Claim(ClaimTypes.Role, role));
			}

			var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Secret"]));
			var token = new JwtSecurityToken(
				issuer: _configuration["JWT:ValidIssuer"],
				audience: _configuration["JWT:ValidAudience"],
				expires: DateTime.UtcNow.AddHours(1),
				claims: authClaims,
				signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
			);

			return Ok(new
			{
				token = new JwtSecurityTokenHandler().WriteToken(token),
				expiration = token.ValidTo
			});
		}




	}
}
