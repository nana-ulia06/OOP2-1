#pragma warning disable SYSLIB0011
using System;
using System.ComponentModel.Design.Serialization;
using System.Data;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.Serialization.Formatters.Soap;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Xml.Serialization;
using System.Xml.Linq;
using System.Xml;
using System.Xml.XPath;
//using System.Runtime.Serialization.Formatters.Soap.dll;
namespace lab13
{
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int PublicYear { get; set; }
        public string PublicHouse { get; set; }

        [NonSerialized]
        public int Price;
        public string Genre { get; set; }
        public Book() { }
        public Book(string title, string author, string publicHouse, int publicYear, int price, string genre)
        {
            Title = title;
            Author = author;
            PublicYear = publicYear;
            PublicHouse = publicHouse;
            Price = price;
            Genre = genre;
        }
        public override string ToString()
        {
            return $"'{Title}'. {Genre}. {PublicHouse}. {PublicYear}. ";
        }
    }
    [Serializable]
    public sealed class TextBook : Book
    {
        public string Subject;
        public TextBook() { }
        public TextBook(string subject, string title, string author, string publicHouse, int publicYear, int price, string genre) : base(title, author, publicHouse, publicYear, price, genre)
        {
            Subject = subject;
        }
        public override string ToString()
        {
            return $"Subject: {Subject}. '{Title}'. {Genre}. {PublicHouse}. {PublicYear}. ";
        }
    }
    public interface IFormatter
    {
        SerializationBinder Binder { get; set; }
        StreamingContext Context { get; set; }
        ISurrogateSelector SurrogateSelector { get; set; }
        object Deserialize(Stream serializationStream);
        void Serialize(Stream serializationStream, object graph);
    }
    static class SerialBinFormatter
    {
        public static void SaveBinaryFormat(object obj, string fileName)
        {
            BinaryFormatter formatter = new BinaryFormatter();
            using (FileStream fs = new FileStream(fileName, FileMode.Create, FileAccess.Write))
            {
                formatter.Serialize(fs, obj);
            }
        }
        public static void LoadFromBinary(string fileName)
        {
            BinaryFormatter binFormat = new BinaryFormatter();
            using (Stream s = File.OpenRead(fileName))
            {
                TextBook txtBook = (TextBook)binFormat.Deserialize(s);
            }
        }
    }
    static class SerialSoapFormatter
    {
        public static void SoapWriteFile(object obj, string fileName)
        {
            SoapFormatter formatter1 = new SoapFormatter();
            using (FileStream fs1 = new FileStream(fileName, FileMode.Create, FileAccess.Write))
            {
                formatter1.Serialize(fs1, fileName);
            }
        }
        public static void LoadFromSoap(string fileName)
        {
            SoapFormatter formatter1 = new SoapFormatter();
            using (Stream s = File.OpenRead(fileName))
            {
                TextBook textBook = (TextBook)formatter1.Deserialize(s);
            }
        }
    }
    static class SerialXMLFormatter
    {
        public static void XMLWriteFile<T>(T obj, string fileName)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(T));
            using (FileStream fs = new FileStream(fileName, FileMode.OpenOrCreate))
            {
                serializer.Serialize(fs, obj);
            }
        }
        public static T LoadFromXML<T>(string fileName)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(T));
            using (FileStream fs = new FileStream(fileName, FileMode.OpenOrCreate))
            {
                return (T)serializer.Deserialize(fs);
            }
        }
    }
    public class Program
    {
        static void Main()
        {
            var textBook = new TextBook("English", "English in college", "BelSTU", "Library of BelSTU", 2024, 20, "Study literature");

            //serialization

            var jsonString = JsonSerializer.Serialize(textBook);
            Console.WriteLine(jsonString);
            Console.WriteLine("Учебник сериализован в json");

            SerialXMLFormatter.XMLWriteFile(textBook, "textBook.xml");
            Console.WriteLine("Учебник сериализован в xml");

            /*SerialBinFormatter.SaveBinaryFormat(textBook, "binData.dat");
            Console.WriteLine("Учебник сериализован в binary");*/

            SerialSoapFormatter.SoapWriteFile(textBook, "soapData.dat");
            Console.WriteLine("Учебник сериализован в soap");

            //deserialization

            TextBook? deserTextBook = JsonSerializer.Deserialize<TextBook>(jsonString);
            Console.WriteLine("Учебник десериализован");

            SerialXMLFormatter.LoadFromXML<TextBook>("textBook.xml");
            Console.WriteLine("Учебник десериализован");

            /*SerialBinFormatter.LoadFromBinary("binData.dat");
            Console.WriteLine("Учебник десериализован");*/

            SerialSoapFormatter.LoadFromSoap("soapData.dat");
            Console.WriteLine("Учебник десериализован");

            TextBook[] arrayofTb = new TextBook[]
            {
                new TextBook("Math", "Algebra Basics", "BelSTU", "Library BelSTU", 2022, 15, "Education"),
                new TextBook("Physics", "Physics 101", "BelSTU", "Library BelSTU", 2022, 20, "Science"),
                new TextBook("History", "World History", "BelSTU", "Library BelSTU", 2022, 18, "History"),
                new TextBook("Programming", "C# Basics", "BelSTU", "Library BelSTU", 2022, 25, "Technology")
            };

            Console.WriteLine("Исходный массив tb:");
            foreach (var tb in arrayofTb)
            {
                Console.WriteLine(tb);
            }

            var tbArr = JsonSerializer.Serialize<TextBook[]>(arrayofTb, new JsonSerializerOptions { WriteIndented = true});
            File.WriteAllText("arrayofTb.json", tbArr);
            Console.WriteLine("Массив сериализован в json");

            SerialXMLFormatter.XMLWriteFile<TextBook[]>(arrayofTb, "arrayofTb.xml");
            Console.WriteLine("Массив сериализован в xml");

            string jsonArray = File.ReadAllText("arrayofTb.json");
            TextBook[] deserArrTb = JsonSerializer.Deserialize<TextBook[]>(jsonArray);
            Console.WriteLine("Массив десериализован");

            var deserArrTbxml = SerialXMLFormatter.LoadFromXML<TextBook[]>("arrayofTb.xml");
            Console.WriteLine("Массив десериализован");

            var books1 = new XElement("Books", 
                new XElement("Book", 
                    new XElement("Title", "English in college"),
                    new XElement("Author", "BelSTU"),
                    new XElement("PublicHouse", "Library of BelSTU"),
                    new XElement("PublicYear", 2024),
                    new XElement("Price", 21),
                    new XElement("Genre", "Study literature"),
                    new XElement("Subject", "English")
                ),
                new XElement("Book",
                    new XElement("Title", "Math in college"),
                    new XElement("Author", "BelSTU"),
                    new XElement("PublicHouse", "Library of BelSTU"),
                    new XElement("PublicYear", 2022),
                    new XElement("Price", 20),
                    new XElement("Genre", "Study literature"),
                    new XElement("Subject", "Math")
                ),
                new XElement("Book",
                    new XElement("Title", "Programming in college"),
                    new XElement("Author", "BelSTU"),
                    new XElement("PublicHouse", "Library of BelSTU"),
                    new XElement("PublicYear", 2024),
                    new XElement("Price", 18),
                    new XElement("Genre", "Study literature"),
                    new XElement("Subject", "C#")
                ));
            Console.WriteLine(books1);

            XPathDocument doc = new XPathDocument("books1.xml");
            XPathNavigator nav = doc.CreateNavigator();

            XPathNodeIterator nodes = nav.Select("//Book/Title");
            Console.WriteLine("\nTitles of books1");
            while (nodes.MoveNext())
            {
                Console.WriteLine(nodes.Current.Value);
            }

            XPathNodeIterator prices = nav.Select("//Book[Price='20']");
            Console.WriteLine("\nBook witn price = 20");
            while(prices.MoveNext())
            {
                Console.WriteLine(prices.Current.Value);
            }

            var books2024 = books1.Descendants("Book").Where(b => (int)b.Element("PublicYear") == 2024).Select(b => new
            {
                Title = b.Element("Title").Value,
                Author = b.Element("Author").Value,
                Year = b.Element("PublicYear").Value
            });
            Console.WriteLine("\nBooks of 2024");
            foreach (var book in books2024)
            {
                Console.WriteLine($"{book.Title} by {book.Author}, {book.Year}");
            }

            var bookAuthors = books1.Descendants("Author").Select(a => a.Value);
            Console.WriteLine("\nAuthors of books1");
            foreach (var auth in bookAuthors)
            {
                Console.WriteLine(auth);
            }

            var booksSubjects = books1.Descendants("Subject").Select(s => s.Value);
            Console.WriteLine("\nSubjects of books1");
            foreach (var bksub in booksSubjects)
            {
                Console.WriteLine(bksub);
            }
        }
    }
}