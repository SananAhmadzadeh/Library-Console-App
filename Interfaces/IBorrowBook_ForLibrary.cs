using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryExample.Interfaces
{
    public interface IBorrowBook_ForLibrary
    {
        public void BorrowBook(Guid userId, Guid bookId);
    }
}
