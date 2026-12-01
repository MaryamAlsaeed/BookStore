using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Book_store
{
    internal class Author
    {
        public int AuthorId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }   
        public string? Biography { get; set; }
        public string? DOB { get; set; }

        public List<Book> Books { get; set; } = new();
    }
}
