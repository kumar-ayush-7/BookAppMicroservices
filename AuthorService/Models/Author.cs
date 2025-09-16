namespace AuthorService.Models
{
    public class Author
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Bio { get; set; }

    }
}
