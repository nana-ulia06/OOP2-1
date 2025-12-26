using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab2
{
    public partial class Book
    {
        public int id { get; private set; }
        public string title { get; set; }
        public string author { get; set; }
        public string publishingHouse { get; set; }
        public int yearOfPublish { get; set; }
        public int countOfPages { get; set; }
        public int cost { get; set; }
        public string typeOfBinding { get; set; }

        private static int objectCount = 0;
        public const int countOfBooks = 100;
        public readonly string Shop = "Books whole of The World";
        static Book() //static constructor
        {
            Console.WriteLine("static constructor.");
        }
        public static void printClassInfo() //method for print info about class
        {
            Console.WriteLine($"Класс Book, количество созданных объектов: {objectCount}");
        }
        private Book() // закрытый конструторк
        {
            id = 0;
            title = "unknown";
            author = "unknown";
            publishingHouse = "unknown";
            yearOfPublish = 0;
            countOfPages = 0;
            cost = 0;
            typeOfBinding = "unknown";
            objectCount++;
        }
    }
}
