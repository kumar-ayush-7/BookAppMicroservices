using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    internal class BookDto
    {
        public string? Title { get; set; }
        public int? AuthorId { get; set; }
        public int? GenreId { get; set; }
        public double? Rating { get; set; }
    }
}
