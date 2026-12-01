using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Book_store
{
    internal class Book
    {
        public int BookId { get; set; }
        public string? Title { get; set; }
        public int ISBN { get; set; }
        public double Price { get; set; }
        public int NumofPages { get; set; }
        public int PublishedYear { get; set; }
        public bool InStock { get; set; }


        public int AuthorId { get; set; }  // => FK
        public Author Author { get; set; }  // => navigation

        public int CategoryId { get; set; }  // => FK
        public Category Category { get; set; }  // => navigation
    }
}
