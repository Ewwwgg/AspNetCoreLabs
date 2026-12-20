using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoviesApi.Data;
using MoviesApi.Models;
namespace MoviesApi.Controllers;

[ApiController, Route("api/movies")]
public sealed class MoviesController(MovieContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Movie>>> GetAll(CancellationToken ct) =>
        await db.Movies.AsNoTracking().OrderBy(m => m.Id).ToListAsync(ct);

    [HttpGet("{id:int}")]
    [ProducesResponseType<Movie>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Movie>> Get(int id, CancellationToken ct)
    {
        var movie = await db.Movies.AsNoTracking().SingleOrDefaultAsync(m => m.Id == id, ct);
        return movie is null ? NotFound() : movie;
    }

    [HttpPost]
    [ProducesResponseType<Movie>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Movie>> Create(MovieInput input, CancellationToken ct)
    {
        var movie = new Movie();
        input.ApplyTo(movie);
        db.Movies.Add(movie);
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(Get), new { id = movie.Id }, movie);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, MovieInput input, CancellationToken ct)
    {
        var movie = await db.Movies.FindAsync([id], ct);
        if (movie is null) return NotFound();
        input.ApplyTo(movie);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var movie = await db.Movies.FindAsync([id], ct);
        if (movie is null) return NotFound();
        db.Movies.Remove(movie);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }
}
