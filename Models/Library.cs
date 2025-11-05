using LibraryExample.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryExample.Models
{
    //Library --> List<Book> Books, List<User> Users
    //əgər istifadəçi mövcud deyilsə və ya kitab tapılmırsa BookNotFoundException,
    //UserNotFoundException, BorrowBook metodunda kitab artıq icarədədirsə, InvalidOperationException atin
    //Librarryde olan metodlar
    //public void AddBook(Book book)------------1
    //public void RemoveBook(Guid bookId)-------2
    //public void RegisterUser(User user)--------3
    //public void BorrowBook(Guid userId, Guid bookId)-------4
    //public void ReturnBook(Guid userId, Guid bookId)----------5
    //public List<Book> SearchBooks(string keyword)------------6
    //public void ListAllBooks()-------------7
    //public void ListBorrowedBooks()-------------8
    using LibraryExample.Exceptions;
    public class Library : IAddBook_ForLibrary, IRemoveBook_ForLibrary, IRegisterUser_ForLibrary,
        IBorrowBook_ForLibrary, IReturnBook_ForLibrary, ISearchBooks_ForLibrary, IListAllBooks_ForLibrary, IListBorrowedBooks_ForLibrary
    {
        List<Book> Books = new List<Book>();
        List<User> Users = new List<User>();
        //Kitab əlavə etmək üçün
        public void AddBook(Book book)
        {
            Books.Add(book);
            Console.WriteLine($"{book.Author} adlı müəllifin - {book.BookId} - id-li kitabın qeydiyyatı tamamlandı");
        }
        //İstifadəçi əlavə etmək üçün
        public void RegisterUser(User user)
        {
            if (Users.Count != 0)
            {
                foreach (User _user in Users)
                {
                    if (_user.Equals(user))
                    {
                        throw new UserNotFoundException($"{user.Name} adlı istifadəçi var");
                    }
                }
            }
            else
            {
                Users.Add(user);
                Console.WriteLine($"{user.Name} - adlı və {user.UserId} - id-li istifadəçinin qeydiyyatı tamamlandı");
            }
        }
        public void PrintAllUsers(string name) // istifadecinin id-sini ve onun goturduyu kitablarin siyahisi ucundur
        {
            foreach (var user in Users)
            {
                if (user.Name == name)
                {
                    Console.WriteLine($"User Name: {user.Name} - User ID: {user.UserId}");
                    foreach (var book in user.BorrowedBooks)
                    {
                        Console.WriteLine($"{user.Name} - istifadəçinin təhvil alıdğı kitablardan: {book.Author} - {book.BookId}");
                    }
                }
                else
                {
                    throw new UserNotFoundException($"{name} adlı istifadəçinin qeydiyyatı yoxdu");
                }
            }
        }
        //kitab tehvil almaq ucundur
        public void BorrowBook(Guid userId, Guid bookId)
        {
            foreach (User user in Users)
            {
                if (user.UserId == userId)
                {
                    foreach (Book book in Books)
                    {
                        if (book.BookId == bookId)
                        {
                            Books.Remove(book); //Library daxilində Books-dan book remove edirik
                            user.AddBookForUser(book); //user-in daxilindəki borrowedbooks-a book add edirik
                            book.IsAvailable = true;
                            Console.WriteLine($"{book.Author} - müəllifin {bookId} -li kitabı, {user.Name} - adlı {userId} -li istifadəçi tərəfindən təhvil alındı");
                            return;
                        }
                        else
                        {
                            throw new BookNotFoundException($"{bookId} - idli kitab əvvəl təhvil alınıb yaxud belə bir kitab kitabxanada yoxdur");
                        }
                    }
                }
                else
                {
                    throw new UserNotFoundException($"{userId} - li istifadəçinin qeydiyyatı yoxdur");
                }
            }
            throw new InvalidOperationException($"Təhvil alma əməliyyatı icra edilmədi: {userId} - ID li istifadəçi və {bookId} - ID-li kitab yoxdur");
        }
        //goturulen kitabi kitabxanaya tehvil vermek ucundur
        public void ReturnBook(Guid userId, Guid bookId)
        {
            foreach (User user in Users)
            {
                if (user.UserId == userId)
                {
                    foreach (Book book in user.BorrowedBooks)
                    {
                        if (book.BookId == bookId)
                        {
                            user.BorrowedBooks.Remove(book);
                            Books.Add(book);
                            Console.WriteLine($"{user.Name} adlı istifadəçi {book.BookId} - Id-li kitabı kitabxanaya təhvil verdi");
                            return;
                        }
                        else
                        {
                            throw new BookNotFoundException($"{user.Name} adlı istifadəçi - {bookId} - ID-li kitabı təhvil almayıb");
                        }
                    }
                }
                else
                {
                    throw new UserNotFoundException($"{userId} istifadəçi tapılmadı");
                }
            }
            throw new InvalidOperationException($"Təhvil alma əməliyyatı icra edilmədi: {userId} - ID li istifadəçi və {bookId} - ID-li kitab yoxdur");
        }
        //Kitabxanadaki tehvil alinan alinmayan butun kitablarin siyahisi
        public void ListAllBooks()
        {
            foreach (Book book in Books)
            {
                Console.WriteLine(book.ToString());
            }
        }
        //tehvil alinan kitablarin listi
        public void ListBorrowedBooks()
        {
            foreach (Book book in Books)
            {
                if (book.IsAvailable == true)
                {
                    Console.WriteLine(book.ToString());
                }
            }
        }
        //Kitabxanadan kitab silmək üçündür
        public void RemoveBook(Guid bookId)
        {
            foreach (Book book in Books)
            {
                if (book.BookId == bookId)
                {
                    Books.Remove(book);
                    Console.WriteLine($"{bookId} - ID-li kitab kitabxanadan silindi");
                    return ;
                }
            }
            throw new BookNotFoundException($"Kitabxanada: {bookId} - ID-li kitab tapilmadı");
        }
        //Yazara gore kitablar axtarmaq
        public List<Book> SearchBooks(string keywordBookAuthor)
        {
            List<Book> SearchBooks = new List<Book>();

            foreach (var book in Books)
            {
                if(book.Author == keywordBookAuthor)
                    SearchBooks.Add(book);
                else
                    throw new BookNotFoundException($"{keywordBookAuthor} adlı müəllifin kitabı tapılmadı");
            }
            return SearchBooks;
        }

    }
}
