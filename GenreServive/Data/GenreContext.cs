using GenreServive.Models;
using Microsoft.EntityFrameworkCore;

namespace GenreServive.Data
{
    public class GenreContext : DbContext
    {
        public GenreContext(DbContextOptions<GenreContext> options) : base(options) { }
        public DbSet<Genre> Genres { get; set; }
    }
}
