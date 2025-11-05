using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryExample.Interfaces
{
    public interface IReturnBook_ForLibrary
    {
        public void ReturnBook(Guid userId, Guid bookId);
    }
}
