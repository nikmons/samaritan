using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Samaritan.Api.Data;
using Samaritan.Api.Models;

namespace Samaritan.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QaEnvironmentsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public QaEnvironmentsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<QaEnvironment>>> GetEnvironments()
    {
        return await _context.QaEnvironments
            .Include(e => e.Databases)
            .Include(e => e.SharedDirectories)
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<QaEnvironment>> GetEnvironment(int id)
    {
        var environment = await _context.QaEnvironments
            .Include(e => e.Databases)
            .Include(e => e.SharedDirectories)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (environment == null)
        {
            return NotFound();
        }

        return environment;
    }

    [HttpPost]
    public async Task<ActionResult<QaEnvironment>> CreateEnvironment(QaEnvironment environment)
    {
        environment.CreatedAt = DateTime.UtcNow;
        _context.QaEnvironments.Add(environment);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetEnvironment), new { id = environment.Id }, environment);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateEnvironment(int id, QaEnvironment environment)
    {
        if (id != environment.Id)
        {
            return BadRequest();
        }

        environment.LastUpdatedAt = DateTime.UtcNow;
        _context.Entry(environment).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!EnvironmentExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEnvironment(int id)
    {
        var environment = await _context.QaEnvironments.FindAsync(id);
        if (environment == null)
        {
            return NotFound();
        }

        _context.QaEnvironments.Remove(environment);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool EnvironmentExists(int id)
    {
        return _context.QaEnvironments.Any(e => e.Id == id);
    }
}