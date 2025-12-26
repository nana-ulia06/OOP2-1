using System;
using System.Reflection;
using System.Reflection.Metadata.Ecma335;
namespace lab2
{
    public class Program
    {
        static void Main()
        {
            Book[] books = new Book[5]; //массив объектов

            books[0] = Book.BookCreator(0, "unknown", "unknown", "unknown", 0, 0, 0, "unknown"); // по умолчанию
            books[0].Print();
            books[1] = Book.BookCreator(1, "Alice in Wonderland", "Lewis Carroll", "Macmillan and Co", 1865, 96, 20, "Hardcover");
            books[1].Print();
            books[2] = new Book(2, "Fahrenheut 451", "Ray Bradbury");
            books[2].Print();
            books[3] = Book.BookCreator(3, "A Medicine for Melancholy", "Ray Bradbury", "Doubleday", 1960, 320, 25, "Softcover");
            books[3].Print();
            books[4] = Book.BookCreator(4, "The Master and Margarita", "Mikhail Bulgakov", "YMCA Press", 1966, 528, 15, "Softcover");
            books[4].Print();

            Book.printClassInfo(); //info about class Book

            int num = 100;
            books[1].NewNum(ref num);
            Console.WriteLine($"new count pages of Alice in Wonderland: {books[1].cost}");

            books[1].GetBookInfo(out string bookInform);
            Console.WriteLine($"Book information: {bookInform}");

            Console.WriteLine(books[2].Equals(books[1]));
            Console.WriteLine(books[2].GetHashCode());
            Console.WriteLine(books[2].ToString());

            var bookkk = new {id = 5, title = "To Kill a Mockingbird", author = "Harper Lee", publishingHouse = "Lippincott", yearOfPublish = 1960, countOfPages = 254 , cost = 30, typeOfBinding = "Hardcover"}; //анонимный тип
            Console.WriteLine($"Book: { bookkk.title}, {bookkk.author}, {bookkk.publishingHouse}, {bookkk.yearOfPublish}, {bookkk.countOfPages}, {bookkk.cost}, {bookkk.typeOfBinding}");

            string authorForSearch = "Ray Bradbury"; //книги конкретного автора
            Console.WriteLine($"Books of {authorForSearch}:");
            findBooksOfAuthor(books, authorForSearch);

            static void findBooksOfAuthor(Book[] books, string author)
            {
                bool found = false;
                foreach (var book in books)
                {
                    if (book.author.Equals(author))
                    {
                        book.Print();
                        found = true;
                    }
                }
            }

            int yearAfter = 1950; //книги, выпущенные после 1950 года
            Console.WriteLine($"Books published after {yearAfter}:");
            findBooksOfYear(books, yearAfter);

            static void findBooksOfYear(Book[] books, int yearAfter)
            {
                bool found = false;
                foreach (var book in books)
                {
                    if (book.yearOfPublish > yearAfter)
                    {
                        book.Print();
                        found = true;
                    }
                }
            }

            books[0].PrintShop();
        }
    }
}