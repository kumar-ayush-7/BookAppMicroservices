namespace BookService.Models
{
    public class Book
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public int AuthorId { get; set; }
        public int GenreId { get; set; }
        public DateTime PublicationDate { get; set; }
        public double Rating { get; set; }

    }
}
