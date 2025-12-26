using lab4;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4
{
    public interface ILibraryController : ICloneable
    {
        void PrintBooksAfterYear(int year);
        int CountOfTextBook();
        int ComputePrice();
    }
    public partial class LibraryController : ILibraryController
    {
        private Library<PrintedEdition> library;
        public LibraryController(Library<PrintedEdition> library)
        {
            this.library = library;
        }
        public void PrintBooksAfterYear(int year)
        {
            Console.WriteLine($"books published not earlier than {year}");
            foreach (var book in library.LibraryElements.OfType<Book>())
            {
                if (book.PublicYear >= year)
                {
                    Console.Write(book.Title + ", ");
                }
            }
            Console.WriteLine();
        }
        public int CountOfTextBook()
        {
            return library.LibraryElements.OfType<TextBook>().Count();
        }
        public int ComputePrice()
        {
            int price = 0;
            foreach (var element in library.LibraryElements)
            {
                price += element.Price;
            }
            return price;
        }
        public object Clone()
        {
            var clonedLibrary = new Library();
            //Library<PrintedEdition> clonedLibrary = new Library<PrintedEdition>();
            foreach (var edition in library.LibraryElements)
            {
                if (edition is ICloneable cloneableEdition)
                {
                    clonedLibrary.AddElement((PrintedEdition)cloneableEdition.Clone());
                }
            }
            return new LibraryController(clonedLibrary);
        }
        public Book FindBook(string title)
        {
            var book = library.LibraryElements.OfType<Book>().FirstOrDefault(bk => bk.Title == title);
            if (book == null)
                throw new BookNotFoundException($"Book {title} is not found !");
            return book;
        }
        public void AddEl(Journal el)
        {
            if (el.PublicYear >= 2024 || el.PublicYear <= 0)
                throw new InvalidYearException($"Journal can't has got {el.PublicYear} year of publishing.");
            library.AddElement(el);
        }
        public void AddTB(TextBook TB)
        {
            if (library.LibraryElements.OfType<TextBook>().Any(tb => tb.Title == TB.Title))
                throw new TextBookDuplicateException($"You can't add this textbook cause we have already had it.");
            library.AddElement(TB);
        }
        public void PrintBookDetails(Book book)
        {
            if (book == null)
                throw new NullObjectException("The book is null.");
            Console.WriteLine($"Book Title: {book.Title}");
        }
        public void ReadFile(string filename)
        {
            if (!File.Exists(filename))
                throw new FileNotFoundException($"file is not found");
        }
    }
    public abstract class Library<T>
    {
        private List<T> libraryElements;
        public List<T> LibraryElements
        {
            get { return libraryElements; }
            private set { libraryElements = value; }
        }
        public Library()
        {
            libraryElements = new List<T>();
        }
        public abstract void AddElement(T element);
        public abstract void RemoveElement(T element);
        public void PrintLibrary()
        {
            Console.WriteLine("< - - - LIBRARY - - - >");
            foreach (var element in libraryElements)
            {
                Console.WriteLine(element);
            }
        }
    }
    public class Library : Library<PrintedEdition>
    {
        public override void AddElement(PrintedEdition element)
        {
            LibraryElements.Add(element);
        }

        public override void RemoveElement(PrintedEdition element)
        {
            LibraryElements.Remove(element);
        }
    }
    //lab 6
    public class LibraryException : Exception
    {
        public LibraryException(string message) : base(message) { }
        public LibraryException(string message, Exception innerException) : base(message, innerException) { }
    }
    public class BookNotFoundException : LibraryException
    {
        public BookNotFoundException(string message) : base(message) { }
    }
    public class InvalidYearException : LibraryException
    {
        public InvalidYearException(string message) : base(message) { }
    }
    public class TextBookDuplicateException : LibraryException
    {
        public TextBookDuplicateException(string message) : base(message) { }
    }
    public class NullObjectException : LibraryException
    {
        public NullObjectException(string message) : base(message) { }
    }
}