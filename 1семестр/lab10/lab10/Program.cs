using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using static System.Net.Mime.MediaTypeNames;
using System.Collections;

namespace lab10
{
    public class Book
    {
        public int Id { get; private set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string PublishingHouse { get; set; }
        public int YearOfPublish { get; set; }
        public string TypeOfBinding { get; set; }
        public int CountOfPages { get; set; }
        public int Cost { get; set; }
        public Book(int id, string title, string author, string publicHouse, int yearOfPubl, string typeOdBind, int countOfPages, int cost)
        {
            Id = id;
            Title = title;
            Author = author;
            PublishingHouse = publicHouse;
            YearOfPublish = yearOfPubl;
            TypeOfBinding = typeOdBind;
            CountOfPages = countOfPages;
            Cost = cost;
        }
        public override string ToString()
        {
            return $"Название: {Title}, Автор: {Author}, Издательство: {PublishingHouse}, Год издания: {YearOfPublish}, Тип переплета: {TypeOfBinding}, Количнство страниц: {CountOfPages}.";
        }
    }
    public class BookList<T> where T : Book
    {
        public List<T> Books;
        public BookList()
        {
            Books = new List<T>();
        }
        public void AddBook(T book)
        {
            Books.Add(book);
            //Console.WriteLine($"Книга *{book.Title}* {book.Author}. {book.Title}, {book.Title} год издания, добавлена в список.");
        }
        public void DisplayList()
        {
            Console.WriteLine("\nСписок книг:");
            foreach (var book in Books)
            {
                Console.WriteLine(book);
            }
        }
    }
    public class Names
    {
        public string Name { get; set; }
    }
    public class Faculties
    {
        public string StudentName { get; set; }
        public string FacultyName { get; set; }
    }
    public class Program
    {
        static void Main(string[] args)
        {
            string[] months = { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" };

            int n = 7;
            IEnumerable<string> monthsQuery1 =
                from month in months
                where month.Length == n
                select month;
            foreach (var month in monthsQuery1)
            {
                Console.Write(month + " ");
            }
            Console.WriteLine();

            IEnumerable<string> monthsQuery2 = 
                from month in months
                where new[] { "January", "February", "June", "July", "August", "December" }.Contains(month)
                select month;
            foreach (var month in monthsQuery2)
            {
                Console.Write(month + " ");
            }
            Console.WriteLine();

            var sortedMonths =
                from month in months
                orderby month ascending
                select month;
            foreach (var month in sortedMonths)
            {
                Console.Write(month + " ");
            }
            Console.WriteLine();

            var monthsWithU =
                from month in months
                where month.Contains('u') && month.Length >= 4
                select month;
            foreach (var month in monthsWithU)
            {
                Console.Write(month + " ");
            }
            Console.WriteLine();

            BookList<Book> books = new BookList<Book>();

            books.AddBook(new Book(1, "Война и мир", "Лев Толстой", "Русский вестник", 1869, "Твердый переплет", 567, 34));
            books.AddBook(new Book(2, "Преступление и наказание", "Федор Достоевский", "Русский вестник", 1866, "Мягкий переплет", 224, 26));
            books.AddBook(new Book(3, "Мастер и Маргарита", "Михаил Булгаков", "Журнал Москва", 1967, "Твердый переплет", 256, 26));
            books.AddBook(new Book(4, "Анна Каренина", "Лев Толстой", "Русский вестник", 1877, "Твердый переплет", 456, 40));
            books.AddBook(new Book(5, "Отцы и дети", "Иван Тургенев", "Русский вестник", 1862, "Мягкий переплет", 187, 25));
            books.AddBook(new Book(6, "Евгений Онегин", "Александр Пушкин", "Современник", 1833, "Твердый переплет", 200, 35));
            books.AddBook(new Book(7, "Герой нашего времени", "Михаил Лермонтов", "Современник", 1840, "Твердый переплет", 178, 20));
            books.AddBook(new Book(8, "Чайка", "Антон Чехов", "Артист", 1896, "Мягкий переплет", 100, 22));
            books.AddBook(new Book(9, "Идиот", "Федор Достоевский", "Русский вестник", 1869, "Твердый переплет", 167, 30));
            books.AddBook(new Book(10, "Белая гвардия", "Михаил Булгаков", "Красная новь", 1925, "Мягкий переплет", 234, 19));

            books.DisplayList();

            var booksQuery1 =
                from bks in books.Books
                where bks.Author == "Лев Толстой" && bks.YearOfPublish == 1877
                select bks;

            Console.WriteLine("\nСписок книг Льва Толстого за 1877 год: ");
            foreach (var bks in booksQuery1)
            {
                Console.WriteLine(bks.Title);
            }

            var booksQuery2 =
                from bks in books.Books
                where bks.YearOfPublish > 1865
                select bks;

            Console.WriteLine("\nСписок книг, выпущенных после 1865 года: ");
            foreach (var bks in booksQuery2)
            {
                Console.WriteLine(bks.Title);
            }

            var smallBook = books.Books.OrderBy(book => book.CountOfPages).First();
            Console.WriteLine($"\nСамая тонкая книга: {smallBook.Title}, страниц: {smallBook.CountOfPages}.");

            var bigBooks = books.Books.OrderBy(book => book.CountOfPages).ThenBy(book => book.Cost).Take(5);
            Console.WriteLine("5 самых толстых книг по низкой цене:");
            foreach (var book in bigBooks)
            {
                Console.WriteLine($"Название: {book.Title}, Страниц: {book.CountOfPages}, Цена: {book.Cost}");
            }

            var sortedBooks =
                from bks in books.Books
                orderby bks.Cost ascending
                select bks;
            Console.WriteLine("\nСписок книг, отсортированных по цене:");
            foreach (var book in sortedBooks)
            {
                Console.WriteLine($"Название: {book.Title}, Цена: {book.Cost}.");
            }

            var Query4 =
                from bks in books.Books
                where bks.YearOfPublish > 1860
                orderby bks.Cost ascending
                group bks by bks.TypeOfBinding into bindGroup
                let count = bindGroup.Count()
                where count > 3 // Квантор (условие на группу)
                select new
                {
                    TypeOfBinding = bindGroup.Key,
                    avgCost = bindGroup.Average(book => book.Cost),
                    Books = bindGroup.Select(book => new {book.Title, book.Author})
                };
            Console.WriteLine("\nРезультаты запроса 4: ");
            foreach (var bookGroup in Query4)
            {
                Console.WriteLine($"\nТип переплета: {bookGroup.TypeOfBinding}");
                Console.WriteLine($"Средняя цена: {bookGroup.avgCost}");
                Console.WriteLine("Книги:");
                foreach (var book in bookGroup.Books)
                {
                    Console.WriteLine($" {book.Title}, {book.Author}.");
                }
            }

            List<Names> names = new List<Names>()
            {
                new Names {Name = "Harry Potter"},
                new Names {Name = "Hermione Grainger"},
                new Names {Name = "Ron Weasley"},
                new Names {Name = "Draco Malfoy"},
                new Names {Name = "Polumna Lovegood"},
                new Names {Name = "Newill Longbuttom"},
                new Names {Name = "Grin-de-Vald"},
                new Names {Name = "Tom Riddle"},
                new Names {Name = "Pancy Parkinson"},
                new Names {Name = "Blaze Zabini"}
            };
            List<Faculties> faculties = new List<Faculties>()
            {
                new Faculties {StudentName = "Harry Potter", FacultyName = "Gryffindor"},
                new Faculties {StudentName = "Hermione Grainger", FacultyName = "Gryffindor"},
                new Faculties {StudentName = "Ron Weasley", FacultyName = "Gryffindor"},
                new Faculties {StudentName = "Draco Malfoy", FacultyName = "Slytherin"},
                new Faculties {StudentName = "Polumna Lovegood", FacultyName = "Ravenclow"},
                new Faculties {StudentName = "Newill Longbuttom", FacultyName = "Gryffindor"},
                new Faculties {StudentName = "Grin-de-Vald", FacultyName = "Slytherin"},
                new Faculties {StudentName = "Tom Riddle", FacultyName = "Slytherin"},
                new Faculties {StudentName = "Pancy Parkinson", FacultyName = "Ravenclow"},
                new Faculties {StudentName = "Blaze Zabini", FacultyName = "Ravenclow"}
            };

            var studentFaculty =
                from name in names
                join faculty in faculties on name.Name equals faculty.StudentName
                select new
                {
                    name.Name,
                    faculty.FacultyName
                };
            Console.WriteLine("\nСтуденты и их факультеты:");
            foreach (var studFac in studentFaculty)
            {
                Console.WriteLine($"{studFac.Name}: {studFac.FacultyName}.");
            }
        }
    }
}