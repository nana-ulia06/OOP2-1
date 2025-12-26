using System;
using System.Diagnostics.Metrics;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Xml.Linq;
using System.Diagnostics;
using static lab4.Book;
namespace lab4
{
    public interface IAudioBook
    {
        void Listen();
        void Read();
    }
    abstract class Person
    {
        public abstract void Listen();
        public abstract void Read();
    }
    class User : Person, IAudioBook
    {
        public string nickName { get; set; }
        public User(string NickName)
        {
            nickName = NickName;
        }
        public override void Listen()
        {
            Console.WriteLine($"{nickName} is listening a book as Person");
        }
        public override void Read()
        {
            Console.WriteLine($"{nickName} is reading a book as Person");
        }
        void IAudioBook.Listen()
        {
            Console.WriteLine($"{nickName} is listening a book as IAudioBook");
        }
        void IAudioBook.Read()
        {
            Console.WriteLine($"{nickName} is listening a book as IAudioBook");
        }
    }
    public class PrintedEdition : IAudioBook
    {
        public string Title { get; set; }
        public List<Book.Author> Authors { get; set; }
        public int PublicYear { get; set; }
        public PublishingHouse PublicHouse { get; set; }
        public int Price { get; set; }
        public PrintedEdition(string title, PublishingHouse publicHouse, int publicYear, int price)
        {
            Title = title;
            Authors = new List<Book.Author>();
            PublicYear = publicYear;
            PublicHouse = publicHouse;
            Price = price;
        }
        public override string ToString()
        { 
            return $"{Title}, {Authors}, {PublicHouse}, {PublicYear}";
        }
        public override int GetHashCode()
        {
            return Title.GetHashCode();
        }
        public override bool Equals(object? obj)
        {
            if (obj is PrintedEdition other)
                return Title == other.Title;
            return false;
        }
        public void Listen()
        {
            Console.WriteLine($"now i'm listening this book '{Title}'.");
        }
        public void Read()
        {
            Console.WriteLine($"now i'm reading this book '{Title}'.");
        }
    }
    public class Book : PrintedEdition
    { 
        public string Genre { get; set; }
        public Book(string title, PublishingHouse publicHouse, int publicYear, int price, string genre) : base(title, publicHouse, publicYear, price)
        {
            Genre = genre;
        }
        public override string ToString()
        {
            return $"'{Title}'. {string.Join("", Authors)}. {Genre}. {PublicHouse}. {PublicYear}. ";
        }
        public class Author
        {
            public int id { get; protected set; }
            public string Name { get; set; }
            public string Surname { get; set; }
            public AuthorInfo AuthorInfo { get; set; }
            public Author(string name, string surname)
            {
                Name = name;
                Surname = surname;
            }
            public override string ToString()
            {
                return $"{Name} {Surname}";
            }
        }
    }
    public class Journal : PrintedEdition
    {
        public int PublicNum { get; set; }
        public Journal(int publicNum, string title, PublishingHouse publicHouse, int publicYear, int price) : base(title, publicHouse, publicYear, price)
        {
            PublicNum = publicNum;
        }
        public override string ToString()
        {
            return $"'{Title}'. {PublicHouse}. {PublicYear}. Public Number: {PublicNum}";
        }
    }
    public sealed class TextBook : Book
    {
        public string Subject;
        public TextBook(string subject, string title, PublishingHouse publicHouse, int publicYear, int price, string genre) : base(title, publicHouse, publicYear, price, genre)
        {
            Subject = subject;
        }
        public override string ToString()
        {
            return $"Subject: {Subject}. '{Title}'. {Genre}. {PublicHouse}. {PublicYear}. ";
        }
    }
    
    public class Printer
    {
        public void IAmPrinting(PrintedEdition printedEdition)
        {
            Console.WriteLine(printedEdition.ToString());
        }
    }

    // лабораторная н. 5
    public struct AuthorInfo
    {
        public string Biography { get; set; }
        public AuthorInfo(string biography)
        {
            Biography = biography;
        }
        public override string ToString()
        {
            return $"{Biography}";
        }
    }
    public enum ShopsInCities
    {
        Minsk,
        Grodno,
        Vitebsk,
        Bobruisk,
        Mosty,
        Polotsk
    }

    //lab6
    public class Man
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public Man(string name, int age)
        {
            if (age < 18)
                throw new InvalidDataException("age should be more than 18");
            Age = age;
        }
    }
    public class MyException : Exception
    {
        public MyException(string message) : base(message) { } 
    }
    public class Program {
        public static void Main()
        {
            PublishingHouse publicHouse = new PublishingHouse("Эксмо", "г. Москва, ул. Зорге, 1с1");

            AuthorInfo[] authorInfo = new AuthorInfo[5];
            authorInfo[0] = new AuthorInfo("Лев Толстой (1828–1910) — выдающийся русский писатель, философ и общественный деятель." +
                " Он известен своими величайшими романами \"Война и мир\" и \"Анна Каренина\", которые исследуют темы любви, морали и человеческой природы. " +
                "Толстой также был активным сторонником ненасилия и простоты, что отразилось в его поздних произведениях и личной жизни.");
            authorInfo[1] = new AuthorInfo("Джордж Оруэлл (1903–1950) — английский писатель и журналист, прославившийся своими политическими романами \"1984\" и \"Скотный двор\"." +
                " Его работы часто критикуют тоталитаризм и социальную несправедливость, оставляя глубокое воздействие на общественное сознание.");
            authorInfo[2] = new AuthorInfo("Владимир Набоков (1899–1977) — российско-американский писатель, известный своим изысканным стилем и сложными структурами. " +
                "Его роман \"Лолита\" считается шедевром, исследующим темы любви и одержимости, а также является важным произведением в мировой литературе.");
            authorInfo[3] = new AuthorInfo("Стивен Кинг (род. 1947) — американский писатель, мастер жанра ужасов, фэнтези и научной фантастики. " +
                "Его самые известные произведения, такие как \"Кэрри\", \"Сияние\" и \"It\", стали классикой и были адаптированы в успешные фильмы, " +
                "что сделало его одним из самых продаваемых авторов.");

            Book.Author[] authors = new Book.Author[5];
            authors[0] = new Book.Author("Лев", "Толстой");
            authors[1] = new Book.Author("Джордж", "Оруэлл");
            authors[2] = new Book.Author("Владимир", "Набоков");
            authors[3] = new Book.Author("Стивен", "Кинг");

            Book[] books = new Book[4];
            books[0] = new Book("Война и мир", publicHouse, 1865, 20, "Роман") { Authors = new List<Author> { authors[0] } };
            books[1] = new Book("1984", publicHouse, 1949, 17, "Научная фантастика") { Authors = new List<Author> { authors[1] } };
            books[2] = new Book("Лолита", publicHouse, 1955, 18, "Роман") { Authors = new List<Author> { authors[2] } };

            Journal[] journals = new Journal[4];
            journals[0] = new Journal(1, "VOGUE", publicHouse, 2024, 25);
            journals[1] = new Journal(2, "ELLE", publicHouse, 2024, 25);
            journals[2] = new Journal(3, "ICON", publicHouse, 2024, 25);

            TextBook[] textBooks = new TextBook[4];
            textBooks[0] = new TextBook("English", "English is easy", publicHouse, 2015, 20, "Учебная литература");
            textBooks[1] = new TextBook("Physics", "Physics", publicHouse, 2019, 20, "Учебная литература");
            textBooks[2] = new TextBook("Mathematics", "Math", publicHouse, 2024, 20, "Учебная литература");

            Console.WriteLine("Authors: ");
            Console.WriteLine($"{authors[0]}. {authorInfo[0]}");
            Console.WriteLine($"{authors[1]}. {authorInfo[1]}");
            Console.WriteLine($"{authors[2]}. {authorInfo[2]}");
            Console.WriteLine($"{authors[3]}. {authorInfo[3]}");

            Console.WriteLine("Books: ");
            foreach (var book in books)
            {
                Console.WriteLine(book);
            }

            Console.WriteLine("Journals: ");
            foreach (var journal in journals)
            {
                Console.WriteLine(journal);
            }

            Console.WriteLine("TextBooks: ");
            foreach (var textBook in textBooks)
            {
                Console.WriteLine(textBook);
            }

            books[0].Listen();
            books[2].Read();

            Book boook = new TextBook("Biology", "Whole of the world with biology", publicHouse, 2024, 20,"Study book");
            if (boook is TextBook textBoook)
            {
                textBoook.Listen();
            }
            else
            {
                Console.WriteLine("this book is not a textBook!");
            }

            TextBook myTB = boook as TextBook;
            if (myTB != null)
            {
                myTB.Read();
            }
            Console.WriteLine();

            PrintedEdition[] printEditions = new PrintedEdition[]
            {
                new Book("Зеленая миля", publicHouse, 1996 , 30, "Роман") { Authors = new List<Author> { authors[3] } },
                new Journal(24 , "Незнайка", publicHouse, 2024, 25),
                new TextBook("География", "География и человек", publicHouse, 2023 , 20,"Учебная литература")
            };
            Printer printer = new Printer();
            foreach (var printEdition in printEditions)
            {
                printer.IAmPrinting(printEdition);
            }
            Console.WriteLine();

            User user = new User("uliana");
            user.Listen();
            user.Read();
            Console.WriteLine();

            ShopsInCities[] cities = (ShopsInCities[])Enum.GetValues(typeof(ShopsInCities));
            Console.WriteLine("We have book shops in next cities: ");
            foreach (var city in cities)
            {
                Console.Write(city + ", ");
            }
            Console.WriteLine();

            Library library = new Library();
            Book book1 = new Book("Зеленая миля", publicHouse, 1996, 30, "Роман");
            Journal journal1 = new Journal(24, "Незнайка", publicHouse, 2024, 25);
            TextBook textbook1 = new TextBook("География", "География и человек", publicHouse, 2023, 20, "Учебная литература");
            Book book2 = new Book("Зеленая миля", publicHouse, 1996, 30, "Роман");
            Journal journal2 = new Journal(24, "Незнайка", publicHouse, 2024, 25);
            TextBook textbook2 = new TextBook("География", "География и человек", publicHouse, 2023, 20, "Учебная литература");

            library.AddElement(book1);
            library.AddElement(book2);
            library.AddElement(journal1);
            library.AddElement(journal2);
            library.AddElement(textbook1);
            library.AddElement(textbook2);
            library.RemoveElement(textbook2);
            Console.WriteLine();
            library.PrintLibrary();

            Console.WriteLine();
            LibraryController controller = new LibraryController(library);
            controller.PrintBooksAfterYear(1920);
            int countOfTB = controller.CountOfTextBook();
            Console.WriteLine($"Количество учебников = {countOfTB}");
            int priceOfLibrary = controller.ComputePrice();
            Console.WriteLine($"Общая стоимость изданий равна: {priceOfLibrary}");

            //лаб 6
            Console.WriteLine();
            Library library1 = new Library();
            LibraryController controller1 = new LibraryController(library1);
            try
            {
                library1.AddElement(book1);
                library1.AddElement(book2);
                var findBook = controller1.FindBook("Лолита");
                Console.WriteLine($"Book {findBook.Title} is found !");

                Journal journal3 = new Journal(24, "Heaven's Secret", publicHouse, 0, 25);
                library1.AddElement(journal3);
                controller1.AddEl(journal3);
                Console.WriteLine($"Journal {journal3.Title} with {journal3.PublicYear} is found !");

                library1.AddElement(textbook1);
                library1.AddElement(textbook1);
                controller1.AddTB(textbook1);
                Console.WriteLine($"TextBook {textbook1.Title} is added.");

            }
            catch (BookNotFoundException e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine(e.GetType());
                Console.WriteLine(e.ToString());
                //Console.WriteLine(e.GetBaseException());
            }
                      
            catch (InvalidYearException e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine(e.GetType());
                Console.WriteLine(e.ToString());
                //Console.WriteLine(e.GetBaseException());
            }
            
            catch (TextBookDuplicateException e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine(e.GetType());
                Console.WriteLine(e.ToString());
                //Console.WriteLine(e.GetBaseException());
            }

            try
            {
                int x = 13;
                int y = 0;
                int result = x / y;
                Console.WriteLine(result);
            }
            catch (DivideByZeroException e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine(e.GetType());
                Console.WriteLine(e.ToString());
                //Console.WriteLine(e.GetBaseException());
            }
            try
            {
                int[] array = { 1, 2, 3 };
                Console.WriteLine(array[4]);
            }
            catch (IndexOutOfRangeException e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine(e.GetType());
                Console.WriteLine(e.ToString());
                //Console.WriteLine(e.GetBaseException());
            }
            try
            {
                Book book6 = null;
                library1.AddElement(book6);
                controller1.PrintBookDetails(book6);
                Console.WriteLine($"TextBook {book6.Title} is added.");
            }
            catch (NullObjectException e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine(e.GetType());
                Console.WriteLine(e.ToString());
                //Console.WriteLine(e.GetBaseException());
            }
            try
            {
                Man newMan = new Man("volodya", 16);
            }
            catch (InvalidDataException e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine(e.GetType());
                Console.WriteLine(e.ToString());
                //Console.WriteLine(e.GetBaseException());
            }
            try
            {
                controller1.ReadFile("file1.txt");
            }
            catch (FileNotFoundException e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine(e.GetType());
                Console.WriteLine(e.ToString());
                //Console.WriteLine(e.GetBaseException());
            }


            catch (Exception e)
            {
                Console.WriteLine($"Error {e.Message}");
                Console.WriteLine(e.GetType());
                Console.WriteLine(e.ToString());
                //Console.WriteLine(e.GetBaseException());
            }
            finally
            {
                Console.WriteLine("finally ex 1-4!!!");
            }

            try
            {
                first();
            }
            catch (MyException e)
            {
                Console.WriteLine($"analysed in main: {e.Message}");
            }
            finally
            {
                Console.WriteLine("finally ex 5!!!");
            }

            int[] array1 = GetNumbers();
            Debug.Assert(array1 != null, "array can.t be null");
            Debug.Assert(array1.Length > 0, "array has got minimum one number");
            foreach (int a in array1)
            {
                Console.Write(a + " ");
            }

            List<PrintedEdition> list = new List<PrintedEdition>()
            {
                new Book("букварь", publicHouse, 2020, 26, "учебная литература"),
                new Journal(12, "вуги", publicHouse, 2024, 37),
                new TextBook("физика", "физика 11 класс", publicHouse, 2019, 25, "учебная литература")
            };
            foreach (var edition in list)
            {
                Console.WriteLine($"\n{edition}");
            }
        }
        public static void first()
        {
            try
            {
                second();
            }
            catch (MyException e)
            {
                Console.WriteLine($"analysed in first: {e.Message}");
            }
        }
        public static void second()
        {
            throw new MyException("error in second");
        }
        public static int[] GetNumbers()
        {
            return new int[] { 1, 2 }; // если заменить на null, assert выдает ошибку
        }
    }
}