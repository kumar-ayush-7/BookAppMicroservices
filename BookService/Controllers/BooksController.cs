using BookService.Data;
using BookService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared;

namespace BookService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly BookContext _context;
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public BooksController(BookContext context, HttpClient client, IConfiguration configuration)
        {
            _context = context;
            _httpClient = client;
            _configuration = configuration;
        }
        [HttpGet]
        public async Task<IActionResult> GetBooks()
        {
            var books = await _context.Books.ToListAsync();
            return Ok(books);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetBooksById(int id)
        {
            var book = await _context.Books.FindAsync(id);
            return book is Book ? Ok(book) : NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> CreateBook(BookDto book)
        {
            await _context.AddAsync(new Book()
            {
                Title = book.Title,
                AuthorId = book.AuthorId,
                GenreId = book.GenreId,
                PublicationDate = book.PublicationDate,
                Rating = book.Rating
            });
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBookById(int id, BookDto updater)
        {
            var book = await _context.Books.FindAsync(id);
            if(book is null)
            {
                return NotFound();
            }
            book.Title = updater.Title;
            book.AuthorId = updater.AuthorId;
            book.GenreId = updater.GenreId;
            book.PublicationDate = updater.PublicationDate;
            book.Rating = updater.Rating;
            await _context.SaveChangesAsync();
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBookById(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if(book==null)
            {
                return NotFound();
            }
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet]

        public async Task<IActionResult> GetBookDetailsById(int bookId)
        {
            var book = await _context.Books.FindAsync(bookId);
            if(book == null)
            {
                return NotFound();
            }
            var author = await _httpClient.GetFromJsonAsync<AuthorDto>($"{_configuration["ServiceUrls:AuthorService"]}/{book.AuthorId}");
            var genre = await _httpClient.GetFromJsonAsync<GenreDto>($"{_configuration["ServiceUrls:GenreService"]}/{book.GenreId}");

            return Ok(new BookDetailsDto()
            {
                Title = book.Title,
                AuthorName = author.Name,
                GenreName = genre.Name,
                PublicationDate = book.PublicationDate,
                Rating = book.Rating

            });

        }
    }
}
