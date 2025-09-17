using GenreService.Models;
using Microsoft.EntityFrameworkCore;

namespace GenreService.Data
{
    public class GenreContext : DbContext
    {
        public GenreContext(DbContextOptions<GenreContext> options) : base(options) { }
        public DbSet<Genre> Genres { get; set; }
    }
}
