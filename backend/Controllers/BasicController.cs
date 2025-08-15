using backend.Data;
using backend.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace backend.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class BasicController : ControllerBase
	{
		private readonly ApplicationDbContext _context;
		public BasicController(ApplicationDbContext context)
		{
			_context = context;
		}

		// GET: api/test
		[HttpGet]
		public async Task<ActionResult<IEnumerable<Test>>> GetTests()
		{
			return await _context.Tests.ToListAsync();
		}
		[HttpGet("{id}")]
		public async Task<ActionResult<Test>> GetTest(int id)
		{
			var test = await _context.Tests.FindAsync(id);
			if (test == null)
				return NotFound();
			return test;
		}

		[HttpPost]
		public async Task<ActionResult<Test>> CreateTest(Test test)
		{
			_context.Tests.Add(test);
			await _context.SaveChangesAsync();
			return CreatedAtAction(nameof(GetTest), new { id = test.Id }, test);
		}
		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateTest(int id, Test test)
		{
			if (id != test.Id)
				return BadRequest();

			_context.Entry(test).State = EntityState.Modified;
			await _context.SaveChangesAsync();
			return NoContent();
		}


		// DELETE: api/test/5
		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteTest(int id)
		{
			var test = await _context.Tests.FindAsync(id);
			if (test == null)
				return NotFound();

			_context.Tests.Remove(test);
			await _context.SaveChangesAsync();
			return NoContent();
		}
	}
}
