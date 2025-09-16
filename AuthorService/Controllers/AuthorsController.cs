using AuthorService.Data;
using AuthorService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared;

namespace AuthorService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorsController : ControllerBase
    {
        private readonly AuthorContext _context;

        public AuthorsController(AuthorContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetAuthors()
        {
            var authors = await _context.Authors.ToListAsync();
            return Ok(authors);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAuthorById(int id)
        {
            var author = await _context.Authors.FindAsync(id);
            return author is Author ? Ok(author) : NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAuthor(AuthorDto author)
        {
            await _context.Authors.AddAsync(new Author()
            {
                Name = author.Name,
                Bio = author.Bio
            });
            await _context.SaveChangesAsync();
            return NoContent();

        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAuthor(int id, AuthorDto updater)
        {
            var author = await _context.Authors.FindAsync(id);
            if(author==null)
            {
                return NotFound();
            }
            author.Name = updater.Name;
            author.Bio = updater.Bio;
            await _context.SaveChangesAsync();
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuthorById(int id)
        {
            var author = await _context.Authors.FindAsync(id);
            if(author==null)
            {
                return NotFound();
            }
            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();
            return NoContent();
        }


    }
}
