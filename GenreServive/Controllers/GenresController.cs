using GenreServive.Data;
using GenreServive.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared;

namespace GenreServive.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GenresController : ControllerBase
    {
        private readonly GenreContext _context;
        public GenresController(GenreContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetGenres()
        {
            var genres = await _context.Genres.ToListAsync();
            return Ok(genres);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetGenreById(int id)
        {
            var genre = await _context.Genres.FindAsync(id);
            return genre is Genre ? Ok(genre) : NotFound();

        }
        [HttpPost]
        public async Task<IActionResult> CreateGenre(GenreDto genre)
        {
            await _context.Genres.AddAsync(new Genre()
            {
                Name = genre.Name
            });
            await _context.SaveChangesAsync();
            return NoContent();
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteGenreByName(string genreName)
        {
            var genre = await _context.Genres.FirstAsync(g => g.Name == genreName);
            if(genre == null)
            {
                return NotFound();
            }
            _context.Genres.Remove(genre);
            await _context.SaveChangesAsync();
            return NoContent();
        }

    }
}
