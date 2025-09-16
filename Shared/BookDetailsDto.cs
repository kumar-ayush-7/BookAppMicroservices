using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class BookDetailsDto
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? AuthorName { get; set; }
        public string? GenreName { get; set; }
        public DateTime PublicationDate { get; set; }
        public double Rating { get; set; }
    }

}
}
