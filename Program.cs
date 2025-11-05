////Book --> Guid Id,string Title,string Author,int Year,bool IsAvailable(kitab hal-hazırda icarədədir, yoxsa boşdur)
////User-- > Guid Id,string Name, List<Book> BorrowedBooks
////Library --> List<Book> Books, List<User> Users
////əgər istifadəçi mövcud deyilsə və ya kitab tapılmırsa BookNotFoundException,
////UserNotFoundException, BorrowBook metodunda kitab artıq icarədədirsə, InvalidOperationException atin
////Librarryde olan metodlar
////public void AddBook(Book book)
////public void RemoveBook(Guid bookId)
////public void RegisterUser(User user)
////public void BorrowBook(Guid userId, Guid bookId)
////public void ReturnBook(Guid userId, Guid bookId)
////public List<Book> SearchBooks(string keyword)
////public void ListAllBooks()
////public void ListBorrowedBooks()
////1.Kitab əlavə et
////2. İstifadəçi qeydiyyat
////3. Kitab icarəyə götür
////4. Kitab qaytar
////5. Bütün kitabları göstər
////6. Axtarış
////0. Çıxış
using LibraryExample.Exceptions;
using LibraryExample.Interfaces;
using LibraryExample.Models;
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Text;

Library library = new Library();

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;


while (true)
{
    Console.WriteLine("****************************************");
    Console.WriteLine("===Library===");
    Console.WriteLine("1. Kitabxanaya kitab əlavə et");
    Console.WriteLine("2. İstifadəçi qeydiyyatı");
    Console.WriteLine("3. Kitab icarəyə götür");
    Console.WriteLine("4. Kitabı qaytarmaq");
    Console.WriteLine("5. Bütün kitabları göstər: Təhvil alınanlar daxil");
    Console.WriteLine("6. Axtarış: Müəllifə əsasən");
    Console.WriteLine("7. Kitabxanadan kitabı bir başa silmək");
    Console.WriteLine("0. Kitabxanadan çıxış");
    Console.WriteLine("****************************************");
    Console.WriteLine("Seçim edin: ");
    string secim = Console.ReadLine();



    switch (secim)
    {
        case "1":
            Console.Write("Kitabın Title-nı əlavə edin: ");
            string title = Console.ReadLine();

            Console.Write("Author-u daxil edin: ");
            string author = Console.ReadLine();

            Console.Write("Kitabın nəşr ilini daxil edin: ");
            int year = int.Parse(Console.ReadLine());

            library.AddBook(new Book(title, author, year));
            break;

        case "2":
            try
            {
                Console.Write("İstifadəçinin adı və soyadı: ");
                string name = Console.ReadLine();
                library.RegisterUser(new User(name));
            }
            catch (UserNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            break;
        case "3":
            try
            {
                Console.WriteLine($"İstifadəçinin ID-si üçün ad daxil edin: ");
                string username = Console.ReadLine();
                Console.WriteLine("İstifadəçinin məlumatları və təhvil aldığı kitab varsa bu barədə məlumat: ");
                library.PrintAllUsers(username);
                Console.WriteLine("User Id-sini daxil edin: ");
                Guid _userId = new Guid(Console.ReadLine());
                Console.WriteLine("Kitabın Id-sini daxil edin: ");
                Guid _bookId = new Guid(Console.ReadLine());
                library.BorrowBook(_userId, _bookId);
            }
            catch (BookNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (UserNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            break;
        case "4":
            try
            {
                Console.WriteLine("Userin id-sini daxil edin: ");
                Guid __userId = new Guid(Console.ReadLine());
                Console.WriteLine("Kitabin id-sini daxil edin: ");
                Guid __bookId = new Guid(Console.ReadLine());
                library.ReturnBook(__userId, __bookId);
            }
            catch (BookNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (UserNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            break;
        case "5":
            Console.WriteLine("***************************Kitabxanada olanlar");
            library.ListAllBooks();
            Console.WriteLine("***************************Təhvil alınanlar");
            library.ListBorrowedBooks();
            break;
        case "6":
            Console.WriteLine("Kitabın müəllifini daxil edin: ");
            string keywordBookAuthor = Console.ReadLine();
            foreach (Book book in library.SearchBooks(keywordBookAuthor))
            {
                Console.WriteLine(book.ToString());
            }
            break;
        case "7":
            try
            {
                Console.WriteLine("Silinəcək olan kitabım ID-sini daxil edin: ");
                Guid ___bookId = new Guid(Console.ReadLine());
                library.RemoveBook(___bookId);
            }
            catch (BookNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            break;
        case "0":
            Console.WriteLine("Kitabxanadan çıxış edilir..........");
            return;
        default:
            Console.WriteLine("Yalnız 0-6 arası seçimlər icra edilə bilər");
            break;
    }
}


