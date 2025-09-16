using AuthorService.Models;
using Microsoft.EntityFrameworkCore;

namespace AuthorService.Data
{
    public class AuthorContext : DbContext
    {
        public AuthorContext(DbContextOptions<AuthorContext> options) : base(options) { }
        public DbSet<Author> Authors { get; set; }
    }
}
