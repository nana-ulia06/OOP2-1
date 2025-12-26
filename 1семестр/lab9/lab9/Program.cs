using System;
using System.Globalization;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
namespace lab9
{
    public interface ISet<T>
    {
        public void AddComp(T item);
        public void DeleteComp(T item);
        public bool FindNameComp(string model);
        public void DisplayComputerList();
    }
    public class ComputerSet<T> : ISet<T> where T : Computer
    {
        public List<T> computerList;
        public ComputerSet()
        {
            computerList = new List<T>();
        }
        public void AddComp(T item)
        {
            computerList.Add(item);
            Console.WriteLine($"Компьютер {item.CompModel} добавлен в коллекцию.");
        }
        public void DeleteComp(T item)
        {
            computerList.Remove(item);
            Console.WriteLine($"Компьютер {item.CompModel} удален из коллекции.");
        }
        public bool FindNameComp(string model)
        {
            foreach (var computer in computerList)
            {
                if (computer.CompModel == model)
                {
                    Console.WriteLine($"Компьютер {model} найден (ID: {computer.CompID}).");
                    return true;
                }
            }
            Console.WriteLine($"Компьютер {model} не найден.");
            return false;
        }
        public void DisplayComputerList()
        {
            Console.WriteLine("Список компьютеров:");
            foreach (var computer in computerList)
            {
                Console.WriteLine($"Модель: {computer.CompModel}");
            }
        }
    }
    public class Computer
    {
        public string CompModel { get; set; }
        public int CompID { get; protected set; }
        public Computer(string compModel, int compID)
        {
            CompModel = compModel;
            CompID = compID;
        }
    }
    public class HashSet<T>
    {
        public List<T> HashSetList;
        public HashSet()
        {
            HashSetList = new List<T>();
        }
        public void Addelem(T item)
        {
            HashSetList.Add(item);
            Console.WriteLine($"Элемент {item} добавлен в коллекцию.");
        }
        public void AddRange(IEnumerable<T> items)
        {
            foreach (var item in items)
            {
                Addelem(item);
            }
        }
        public void DeleteNElem(int index, int n)
        {
            HashSetList.RemoveRange(index, n);
            Console.WriteLine($"{n} элементов удалено из коллекции с позиции {index}");
        }
        public void DisplayHashSetList()
        {
            Console.WriteLine("HashSet List:");
            foreach (var item in HashSetList)
            {
                Console.WriteLine($"Element: {item}");
            }
        }
    }
    public class Dictionary<TKey, TValue>
    {
        public List<KeyValuePair<TKey, TValue>> dictionatyList;
        public Dictionary()
        {
            dictionatyList = new List<KeyValuePair<TKey, TValue>>();
        }
        public void AddKeyValue(TKey index, TValue value)
        {
            dictionatyList.Add(new KeyValuePair<TKey, TValue>(index, value));
        }
        public bool FindKeyValue(TKey index, TValue value)
        {
            foreach (var elem in dictionatyList)
            {
                if (EqualityComparer<TKey>.Default.Equals(elem.Key, index) && EqualityComparer<TValue>.Default.Equals(elem.Value, value))
                {
                    Console.WriteLine($"элемент {index}. {value} найден.");
                    return true;
                }
            }
            Console.WriteLine($"элемент {index}. {value} не найден.");
            return false;
        }
        public void DisplayKeyValue()
        {
            Console.WriteLine("Dictionaty List: ");
            foreach (var keyValue in dictionatyList)
            {
                Console.WriteLine($"element: {keyValue.Key}. {keyValue.Value}");
            }
        }
    }
    public class ObservableCollection<T> : INotifyCollectionChanged where T : Computer
    {
        public List<T> observableCollection;
        public event NotifyCollectionChangedEventHandler CollectionChanged;
        public ObservableCollection()
        {
            observableCollection = new List<T>();
        }
        public void AddEl(T item)
        {
            observableCollection.Add(item);
            OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, item.CompModel));
        }

        public void RemoveEl(T item)
        {
            if (observableCollection.Remove(item))
            {
                OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, item.CompModel));
            }
        }
        public void DisplayCollection()
        {
            Console.WriteLine("ObservableCollection: ");
            foreach (var item in observableCollection)
            {
                Console.WriteLine($"Element: {item.CompModel}");
            }
        }
        public virtual void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
        {
            CollectionChanged?.Invoke(this, e);
        }
    }
    public class Program
    {
        static void Main(string[] args)
        {
            //1
            var computerSet = new ComputerSet<Computer>();

            var comp1 = new Computer("ASUS Vivobook 16 X1605ZA-MB855", 1);
            var comp2 = new Computer("Apple Macbook Air 13 M1", 2);
            var comp3 = new Computer("HP 15s-eq2009ci 7K103EA", 3);
            var comp4 = new Computer("Huawei MateBook D 16 MCLF-X 53013WXE", 4);

            computerSet.AddComp(comp1);
            computerSet.AddComp(comp2);
            computerSet.AddComp(comp3);
            computerSet.AddComp(comp4);
            Console.WriteLine();

            computerSet.DisplayComputerList();
            Console.WriteLine();

            computerSet.FindNameComp("HP 15s-eq2009ci 7K103EA");
            computerSet.DeleteComp(comp3);
            Console.WriteLine();

            computerSet.DisplayComputerList();
            Console.WriteLine();

            //2
            var hashSet = new HashSet<object>();

            hashSet.Addelem(12);
            hashSet.Addelem(true);
            hashSet.Addelem(254);
            hashSet.Addelem('s');
            hashSet.Addelem(1.2);
            hashSet.Addelem(38565363);
            hashSet.Addelem(3767);
            hashSet.Addelem("i love my mom and dad and brother");
            Console.WriteLine();

            hashSet.DisplayHashSetList();
            Console.WriteLine();

            hashSet.DeleteNElem(3, 2);
            Console.WriteLine();

            hashSet.DisplayHashSetList();
            Console.WriteLine();

            var hashItems = new List<object> { "new item", 14, false, 'a' };

            hashSet.AddRange(hashItems);
            Console.WriteLine();

            hashSet.DisplayHashSetList();
            Console.WriteLine();

            var hashCollection = new Dictionary<int, object>();

            hashCollection.AddKeyValue(1, "lala");
            hashCollection.AddKeyValue(2, 1508);
            hashCollection.AddKeyValue(3, 'a');
            hashCollection.AddKeyValue(4, 254);
            hashCollection.AddKeyValue(5, 032798759);

            hashCollection.DisplayKeyValue();
            Console.WriteLine();

            hashCollection.FindKeyValue(2, 1508);
            hashCollection.FindKeyValue(6, 56);
            Console.WriteLine();

            //3
            var observableColl = new ObservableCollection<Computer>();

            var comp5 = new Computer("ASUS Vivobook 16 X1605ZA-MB855", 1);
            var comp6 = new Computer("Apple Macbook Air 13 M1", 2);
            var comp7 = new Computer("HP 15s-eq2009ci 7K103EA", 3);

            observableColl.CollectionChanged += ObservableColl_CollectionChanged;

            observableColl.AddEl(comp5);
            observableColl.AddEl(comp6);
            observableColl.AddEl(comp7);
            Console.WriteLine();

            observableColl.DisplayCollection();
            Console.WriteLine();

            observableColl.RemoveEl(comp6);
            Console.WriteLine();

            observableColl.DisplayCollection();
        }
        public static void ObservableColl_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    Console.WriteLine($"Добавлен элемент: {e.NewItems?[0]}");
                    break;
                case NotifyCollectionChangedAction.Remove:
                    Console.WriteLine($"Удален элемент: {e.OldItems?[0]}");
                    break;
            }
        }
    }
}