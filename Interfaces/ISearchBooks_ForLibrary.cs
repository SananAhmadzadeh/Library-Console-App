using LibraryExample.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryExample.Interfaces
{
    public interface ISearchBooks_ForLibrary
    {
        public List<Book> SearchBooks(string keyword);
    }
}
