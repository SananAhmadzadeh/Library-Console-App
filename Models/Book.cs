using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryExample.Models
{
    //Book --> Guid Id,string Title,string Author,int Year,bool IsAvailable(kitab hal-hazırda icarədədir, yoxsa boşdur)
    public class Book
    {
        public Guid BookId { get; set; } 
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public bool IsAvailable { get; set; }
        public Book(string title, string author, int year)
        {
            this.Title = title;
            this.Author = author;
            this.Year = year;
            BookId = Guid.NewGuid();
        }

        public override string ToString()
        {
            return $"Title: {Title}, Author: {Author}, Year: {Year}, Available: {IsAvailable}, BookId: {BookId}";
        }
    }
}
