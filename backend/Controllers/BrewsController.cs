using backend.Data;
using backend.DTOs;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BrewsController : ControllerBase
{
    private readonly AppDbContext _context;

    public BrewsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/brews
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BrewDto>>> GetBrews()
    {
        var brews = await _context.Brews
            .Select(b => new BrewDto
            {
                Id = b.Id,
                Beans = b.Beans,
                Method = b.Method,
                CoffeeGrams = b.CoffeeGrams,
                WaterGrams = b.WaterGrams,
                Rating = b.Rating,
                TastingNotes = b.TastingNotes
            })
            .ToListAsync();

        return Ok(brews);
    }

    // GET: api/brews/5
    [HttpGet("{id}")]
    public async Task<ActionResult<BrewDto>> GetBrew(int id)
    {
        var brew = await _context.Brews.FindAsync(id);

        if (brew == null)
            return NotFound();

        return Ok(new BrewDto
        {
            Id = brew.Id,
            Beans = brew.Beans,
            Method = brew.Method,
            CoffeeGrams = brew.CoffeeGrams,
            WaterGrams = brew.WaterGrams,
            Rating = brew.Rating,
            TastingNotes = brew.TastingNotes
        });
    }

    // POST: api/brews
    [HttpPost]
    public async Task<ActionResult<BrewDto>> CreateBrew(CreateBrewDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var brew = new Brew
        {
            Beans = dto.Beans,
            Method = dto.Method,
            CoffeeGrams = dto.CoffeeGrams,
            WaterGrams = dto.WaterGrams,
            Rating = dto.Rating,
            TastingNotes = dto.TastingNotes
        };

        _context.Brews.Add(brew);
        await _context.SaveChangesAsync();

        var result = new BrewDto
        {
            Id = brew.Id,
            Beans = brew.Beans,
            Method = brew.Method,
            CoffeeGrams = brew.CoffeeGrams,
            WaterGrams = brew.WaterGrams,
            Rating = brew.Rating,
            TastingNotes = brew.TastingNotes
        };

        return CreatedAtAction(nameof(GetBrew), new { id = brew.Id }, result);
    }

    // PUT: api/brews/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBrew(int id, UpdateBrewDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var brew = await _context.Brews.FindAsync(id);

        if (brew == null)
            return NotFound();

        brew.Beans = dto.Beans;
        brew.Method = dto.Method;
        brew.CoffeeGrams = dto.CoffeeGrams;
        brew.WaterGrams = dto.WaterGrams;
        brew.Rating = dto.Rating;
        brew.TastingNotes = dto.TastingNotes;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/brews/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBrew(int id)
    {
        var brew = await _context.Brews.FindAsync(id);

        if (brew == null)
            return NotFound();

        _context.Brews.Remove(brew);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}