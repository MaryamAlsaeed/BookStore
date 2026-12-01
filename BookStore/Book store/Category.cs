using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Book_store
{
    internal class Category
    {
        public int CategoryId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }

        public List<Book> Books { get; set; } = new();

    }
}
