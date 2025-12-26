using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab2
{
    public partial class Book
    {
        public void Print()
        {
            Console.WriteLine($"Book: {title}, {author}, {publishingHouse}, {yearOfPublish}, {countOfPages}, {cost}, {typeOfBinding}");
        }
        public void PrintShop()
        {
            Console.WriteLine($"Shop '{Shop}'  has got this count of books: {countOfBooks}");
        }

        public static Book BookCreator(int ID, string Title, string Author, string publHouse, int Year, int Count, int Cost, string TypeOfBinding)
        {
            Book book = new Book
            {
                id = ID, // с параметрами
                title = Title,
                author = Author,
                publishingHouse = publHouse,
                yearOfPublish = Year,
                countOfPages = Count,
                cost = Cost,
                typeOfBinding = TypeOfBinding,
            };
            return book;
        }
        public Book(int ID, string Title, string Author) : this()
        {
            id = ID; // без параметров
            title = Title;
            author = Author;
        }
        public void NewNum(ref int num) //ref-параметр
        {
            cost = num;
        }
        public void GetBookInfo(out string inform) //out-параметр
        {
            inform = $"{title} by {author} was published in {yearOfPublish}";
        }
        public override bool Equals(object? obj) //equals для сравнения объектов
        {
           if (obj is Book book)
            {
                return book.yearOfPublish == yearOfPublish;
            } return false;
        }
        public override int GetHashCode() //getHashCode для алгоритма вычисления хэша
        {
            return title.GetHashCode();
        }
        public override string ToString() //toString вывода строки
        {
            return author.ToString();
        }
    }
}
