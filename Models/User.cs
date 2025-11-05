using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace LibraryExample.Models
{
    //User-- > Guid Id,string Name, List<Book> BorrowedBooks
    public class User
    {
        public Guid UserId { get; set; }
        public string Name { get; set; }
        public List<Book> BorrowedBooks = new List<Book>();
        public User(string name)
        {
            this.Name = name;
            UserId = Guid.NewGuid();
        }

        public void AddBookForUser(Book book)
        {
            BorrowedBooks.Add(book);
        }

        public override string ToString()
        {
            return $"Name: {Name}, User Id: {UserId}";
        }
        public override bool Equals(object obj)
        {
            if (obj is User other)
                return Name.Equals(other.Name);
            return false;
        }
    }
}
