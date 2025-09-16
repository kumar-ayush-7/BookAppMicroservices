using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class BookDto
    {
        public required string Title { get; set; }
        public int AuthorId { get; set; }
        public int GenreId { get; set; }
        public required DateTime PublicationDate { get; set; }
        public required double Rating { get; set; }
    }
}
