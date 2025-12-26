using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography.X509Certificates;
using System.IO;
using System.Globalization;

namespace lab3
{
    //lab7
    public interface IMyFunctions<T> //1
    {
        public void Add(T item);
        public void Delete(T item);
        public void View(T item);
    }
    public class CollectionType<T> : IMyFunctions<T> where T : struct //2
    {
        public MyList<T> List { get; set; }
        public CollectionType()
        {
            List = new MyList<T>(default(T));
        }
        public void Add(T item)
        {
            try
            {
                List.Add(item);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при добавлении: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Попытка добавить элемент завершена.");
            }
        }
        public void Delete(T item)
        {
            try
            {
                if (List == null)
                {
                    Console.WriteLine("Элемент не найден.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при удалении: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Попытка удалить элемент завершена.");
            }
        }
        public void View(T item)
        {
            Console.WriteLine($"Просмотр элемента: {item}");
        }
        public void FindByPredicate(Predicate<T> predicate)
        {
            Console.WriteLine("\nresults of predicate search: ");
            foreach (var item in List)
            {
                if (predicate(item))
                {
                    Console.WriteLine(item);
                }
            }
        }
        public void SaveToFile(string filename) //5
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(filename))
                {
                    foreach (var item in List)
                    {
                        sw.WriteLine(item.ToString());
                    }
                }
                Console.WriteLine("Данные успешно сохранены.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ошибка при сохранении в файл. {ex.Message}");
            }
        }
        public void ReadFromFile(string filename)
        {
            try
            {
                using (StreamReader sr = new StreamReader(filename))
                {
                    string line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        if (TryRead(line, out T item))
                        {
                            List.Add(item);
                        }
                    }
                }
                Console.WriteLine("Данные прочитаны.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ошибка при чтении из файла. {ex.Message}");
            }
        }
        public bool TryRead(string line, out T item)
        {
            try
            {
                item = (T)Convert.ChangeType(line, typeof(T));
                return true;
            }
            catch
            {
                item = default!;
                return false;
            }
        }
    }
    public class PrintedEdition //4
    {
        public List<Book> Books { get; set; }
        public List<TextBook> TextBooks { get; set; }
        public List<Journal> Journals { get; set; }
        public string Title { get; set; }
        public int PublicYear { get; set; }
        public string PublicHouse { get; set; }
        public int Price { get; set; }
        public PrintedEdition(string title, string publicHouse, int publicYear, int price)
        {
            Title = title;
            PublicYear = publicYear;
            PublicHouse = publicHouse;
            Price = price;
        }
        public override string ToString()
        {
            return $"{Title}, {PublicHouse}, {PublicYear}";
        }
    }
    public class Book : PrintedEdition
    {
        public string Genre { get; set; }
        public Book(string title, string publicHouse, int publicYear, int price, string genre) : base(title, publicHouse, publicYear, price)
        {
            Genre = genre;
        }
        public override string ToString()
        {
            return $"'{Title}'. {Genre}. {PublicHouse}. {PublicYear}. ";
        }
    }
    public class Journal : PrintedEdition
    {
        public int PublicNum { get; set; }
        public Journal(int publicNum, string title, string publicHouse, int publicYear, int price) : base(title, publicHouse, publicYear, price)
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
        public TextBook(string subject, string title, string publicHouse, int publicYear, int price, string genre) : base(title, publicHouse, publicYear, price, genre)
        {
            Subject = subject;
        }
        public override string ToString()
        {
            return $"Subject: {Subject}. '{Title}'. {Genre}. {PublicHouse}. {PublicYear}. ";
        }
    }
    public class PrintedEditionList
    {
        public List<PrintedEdition> editions;
        public PrintedEditionList()
        {
            editions = new List<PrintedEdition>();
        }
        public void Add(PrintedEdition edition)
        {
            editions.Add(edition);
            Console.WriteLine($"{edition} is added");
        }
        public void Delete(PrintedEdition edition)
        {
            editions.Remove(edition);
            Console.WriteLine($"{edition} is deleted");
        }
        public void View()
        {
            Console.WriteLine($"PrintedEditionList is viewed");
            foreach (var edition in editions)
            {
                Console.Write(edition + " ");
            }
        }
        public void FindByPredicate(Predicate<PrintedEdition> predicate)
        {
            Console.WriteLine("\nresults of predicate search: ");
            foreach (var edition in editions)
            {
                if (predicate(edition))
                {
                    Console.Write(edition);
                }
            }
        }
    }
    public class MyList<T> : IEnumerable<T>
    {
        public MyList(T data)
        {
            Data = data;
            Next = null;
            head = this;
            tail = this;
        }
        public T Data { get; set; }
        public MyList<T>? Next { get; set; }
        private MyList<T>? head;
        private MyList<T>? tail;
        private int count = 1;

        public void Add(T data)
        {
            MyList<T> list = new MyList<T>(data);
            tail!.Next = list;
            tail = list;
        }
        public void Delete(T data)
        {
            MyList<T>? current = head;
            MyList<T>? previous = null;

            while (current != null)
            {
                if (current.Data.Equals(data))
                {
                    if (previous != null)
                    {
                        previous.Next = current.Next;
                    }
                    else
                    {
                        head = current.Next; // Обновление head
                    }

                    if (current.Next == null)
                    {
                        tail = previous; // Обновление tail
                    }
                }

                previous = current;
                current = current.Next;
            }
        }
        public void AddToPosition(int position, T data)
        {
            if (position < 0 || position > count)
            {
                Console.WriteLine("error");
                return;
            }
            MyList<T> list = new MyList<T>(data);
            if (position == 0)
            {
                list.Next = head;
                head = list;
            } else
            {
                MyList<T>? current = head;
                for (int i = 0; i < position - 1; i++)
                {
                    current = current.Next;
                }
                list.Next = current?.Next;
                current.Next = list;
            }
            count++;
        }
        public void DeleteFromPosition(int position)
        {
            if (position < 0 || position >= count)
            {
                Console.WriteLine("error");
                return;
            }
            if (position == 0)
            {
                head = head?.Next;
            } else
            {
                MyList<T>? current = head;
                for (int i=0;i<position -1;i++)
                {
                    current = current.Next;
                }
                current.Next = current.Next?.Next;
            }
            count--;
        }
        public IEnumerator<T> GetEnumerator()
        {
            MyList<T>? current = head;
            while (current != null)
            {
                yield return current.Data;
                current = current.Next;
            }
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
        public class Production //2
        {
            private int id_prod { get; set; }
            public string name { get; set; }
            public Production(int ID_prod, string Name)
            {
                id_prod = ID_prod;
                name = Name;
                Console.WriteLine($"name of production: {name}");
            }
        }
        public class Developer //3
        {
            private int id { get; set; }
            public string fio { get; set; }
            public string department { get; set; }
            public Developer(int ID, string FIO, string dep)
            {
                id = ID;
                fio = FIO;
                department = dep;
                Console.WriteLine($"developer: {fio}, department: {department}");
            }
        }
        public void RemoveLast()
        {
            if (head.Next == null)
            {
                head = null;
                tail = null;
            } else
            {
                MyList<T>? current = head;
                while (current.Next?.Next != null)
                {
                    current = current.Next;
                }
                current.Next = null;
                tail = current;
            } count--;
        }

        //перегруженные операции
        public static MyList<T> operator +(MyList<T> list, (int position, T data) item)
        {
            MyList<T> newList = new MyList<T>(list.Data);
            MyList<T>? current = list.Next;
            while (current != null)
            {
                newList.Add(current.Data);
                current = current.Next;
            }
            newList.AddToPosition(item.position, item.data);
            return newList;
        }
        public static MyList<T> operator >>(MyList<T> list, (int position, T data) item)
        {
            MyList<T> newList = new MyList<T>(list.Data);
            MyList<T>? current = list.Next;
            while (current != null)
            {
                newList.Delete(current.Data);
                current = current.Next;
            }
            newList.AddToPosition(item.position, item.data);
            return newList;
        }
        public static bool operator !=(MyList<T> list1, MyList<T> list2)
        {
            // Если оба списка null, они равны
            if (list1 is null && list2 is null)
                return false;

            // Если один из списков null, они не равны
            if (list1 is null || list2 is null)
                return true;

            // Сравниваем количество элементов
            if (list1.count != list2.count)
                return true;

            var current1 = list1.head;
            var current2 = list2.head;

            while (current1 != null && current2 != null)
            {
                if (!current1.Data.Equals(current2.Data))
                    return true;

                current1 = current1.Next;
                current2 = current2.Next;
            }

            return false; // Если все элементы равны, списки равны
        }
        public static bool operator ==(MyList<T> list1, MyList<T> list2)
        {
            return !(list1 != list2);
        }
    }
    static class StatisticOperation //4-5
    {
        public static int sum(this MyList<int> list)
        {
            int sum = 0;
            foreach (var i in list)
            {
                sum += i;
            }
            return sum;
        }
        public static int diffBetween(this MyList<int> list)
        {
            int max = list.Max();
            int min = list.Min();
            return max - min;
        }
        public static int countOfList(this MyList<int> list)
        {
            return list.Count()+1;
        }
        // Методы расширения
        public static string LongestWord(this string str)
        {
            var words = str.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string longest = string.Empty;
            foreach (var word in words)
            {
                if (word.Length > longest.Length) longest = word;
            }
            return longest;
        }
        public static void RemoveLast(this MyList<string> list)
        {
            list.RemoveLast();
        }
    }
    public class Program
    {
        public static void Main()
        {
            /*MyList<int> myList = new MyList<int>(2);
            myList.Add(1);
            myList.Add(5);
            myList.Add(3);
            myList.Add(67);
            Console.WriteLine("list: ");
            foreach (var i in myList)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();

            myList.AddToPosition(4, 8);
            Console.WriteLine("Список после добавления 8 на позицию 4:");
            foreach (var i in myList)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();
            myList.DeleteFromPosition(2);
            Console.WriteLine("Список после удаления элемента на позиции 2:");
            foreach (var i in myList)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();
            myList.Delete(3);
            Console.WriteLine("Список после удаления:");
            foreach (var i in myList)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();

            Console.WriteLine($"Сумма элементов: {myList.sum()}");
            Console.WriteLine($"Разница между максимумом и минимумом: {myList.diffBetween()}");
            Console.WriteLine($"Количество элементов в списке: {myList.countOfList()}");

            //методы расширения
            MyList<string> listStr = new MyList<string>("mommy");
            listStr.Add("dad");
            listStr.Add("fridge");
            listStr.Add("belstu");
            Console.WriteLine("list: ");
            foreach (var i in listStr)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();

            string sentence = "i love belarus and my little town mosty";
            Console.WriteLine(sentence);
            Console.WriteLine($"longest word: {sentence.LongestWord()}");

            listStr.RemoveLast();
            Console.WriteLine("Список после удаления последнего элемента:");
            foreach (var i in listStr)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();

            var prod = new MyList<int>.Production(1, "tech_five");
            var devel = new MyList<int>.Developer(1, "duzhik uliana sergeevna", "it-department");

            MyList<int> myList1 = new MyList<int>(1);
            myList1.Add(2);
            myList1.Add(3);

            MyList<int> myList2 = new MyList<int>(1);
            myList2.Add(2);
            myList2.Add(3);

            MyList<int> myList3 = new MyList<int>(4);
            myList3.Add(5);
            myList3.Add(6);

            Console.WriteLine(myList1 == myList2);
            Console.WriteLine(myList1 != myList3);*/

            //лаб7

            var intCollection = new CollectionType<int>(); //3
            intCollection.Add(1);
            intCollection.Add(2);
            intCollection.Add(3);
            Console.WriteLine("Список целых чисел:");
            foreach (var i in intCollection.List)
            {
                Console.Write(i + " ");
            }
            
            intCollection.FindByPredicate(item => item == 3);

            intCollection.SaveToFile("lab3.txt");
            intCollection.ReadFromFile("lab3.txt");

            var doubleCollection = new CollectionType<double>();
            doubleCollection.Add(1.123);
            doubleCollection.Add(5.76);
            doubleCollection.Add(1.78);
            Console.WriteLine("Список вещественных чисел:");
            foreach (var d in doubleCollection.List)
            {
                Console.Write(d + " ");
            }
            Console.WriteLine();

            var boolCollection = new CollectionType<bool>();
            boolCollection.Add(true);
            boolCollection.Add(true);
            boolCollection.Add(false);
            Console.WriteLine("Список буллевых значений:");
            foreach (var b in boolCollection.List)
            {
                Console.Write(b + " ");
            }
            Console.WriteLine();

            var byteCollection = new CollectionType<byte>();
            byteCollection.Add(45);
            byteCollection.Add(67);
            byteCollection.Add(12);
            Console.WriteLine("Список целых чисел:");
            foreach (var b in byteCollection.List)
            {
                Console.Write(b + " ");
            }
            Console.WriteLine();

            var charCollection = new CollectionType<char>();
            charCollection.Add('a');
            charCollection.Add('b');
            charCollection.Add('c');
            Console.WriteLine("Список символов:");
            foreach (var c in charCollection.List)
            {
                Console.Write(c + " ");
            }
            Console.WriteLine();

            List<PrintedEdition> editions = new()
            {
                new Book("Портрет Дориана Грея", "<Эксмо>. г. Минск, ул. Белорусская, 21", 1891, 23, "Художественная литература"),
                new TextBook("Химия", "Химия. 10 класс", "<Эксмо>. г. Минск, ул. Белорусская, 21", 2024, 0, "Учебная литература"),
                new Journal(14, "Отчаянные домохозяйки", "<Эксмо>. г. Минск, ул. Белорусская, 21", 2023, 10)
            };
            foreach (var edition in editions)
            {
                Console.WriteLine(edition);
            }
        }
    }
}