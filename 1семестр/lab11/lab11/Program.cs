using System;
using System.Reflection;
using System.IO;
using System.Collections.Generic;
using System.Net.Http.Headers;
namespace lab11
{
    public static class Reflector
    {
        public static string GetAssemblyName(string getAssemblyName)
        {
            Type type = Type.GetType(getAssemblyName);
            return type?.Assembly.FullName ?? string.Empty;
        }
        public static bool PublicConstructors(string publicConstructors)
        {
            Type type = Type.GetType(publicConstructors);
            return type?.GetConstructors(BindingFlags.Public | BindingFlags.Instance).Any() ?? false;
        }
        public static IEnumerable<string> GetPublicMethods(string getPublicMethods)
        {
            Type type = Type.GetType(getPublicMethods);
            return type?.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static).Select(m => m.Name) ?? Enumerable.Empty<string>();
        }
        public static IEnumerable<string> GetPropsFieldsInfo(string getPropsFieldsInfo)
        {
            Type type = Type.GetType(getPropsFieldsInfo);
            var props = type?.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static).Select(p => p.Name);
            var fields = type?.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static).Select(f => f.Name);
            return props.Concat(fields) ?? Enumerable.Empty<string>();
        }
        public static IEnumerable<string> GetRealiseInterface(string getRealiseInterface)
        {
            Type type = Type.GetType(getRealiseInterface);
            return type?.GetInterfaces().Select(i => i.Name) ?? Enumerable.Empty<string>();
        }
        public static IEnumerable<string> GetMethodsNameByUser(string getMethodsNameByUser, Type parametrType)
        {
            Type type = Type.GetType(getMethodsNameByUser);
            if (type == null)
            {
                Console.WriteLine($"Класс '{getMethodsNameByUser}' не найден.");
                return Enumerable.Empty<string>();
            }
            var methods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static)
                      .Where(m => m.GetParameters().Any(p => p.ParameterType == parametrType))
                      .Select(m => m.Name);

            return methods;
        }
        public static void InvokeMethod(object obj, string methodName, params object[] args)
        {
            Type type = obj.GetType();
            MethodInfo method = type.GetMethod(methodName);

            if(method == null)
            {
                Console.WriteLine("Метод не найден");
                return;
            }

            var paramInfo = method.GetParameters();
            if(paramInfo.Length != args.Length)
            {
                Console.WriteLine($"Неверное количество аргументов. Ожидалось: {paramInfo.Length}, получено: {args.Length}");
                return;
            }

            object[] parametrs = new object[args.Length];
            for(int i=0;i<args.Length; i++)
            {
                parametrs[i] = Convert.ChangeType(args[i], paramInfo[i].ParameterType);
            }

            var result = method.Invoke(obj, parametrs);
            Console.WriteLine($"Результат вызова метода {methodName}: {result}");
        }
        public static void WriteToFile(string fileName, string className)
        {
            var info = new
            {
                assemblyName = GetAssemblyName(className),
                publicConstr = PublicConstructors(className),
                publicMeth = GetPublicMethods(className).ToList(),
                propsFields = GetPropsFieldsInfo(className).ToList(),
                realiseInterface = GetRealiseInterface(className).ToList()
            };
            try
            {
                using (StreamWriter sw = new StreamWriter(fileName))
                {
                    sw.WriteLine($"Assembly Name: {info.assemblyName}");
                    sw.WriteLine($"Public Constructors: {info.publicConstr}");
                    sw.WriteLine($"Public Methods: ");
                    foreach (var m in info.publicMeth)
                    {
                        sw.WriteLine(m);
                    }
                    sw.WriteLine($"Props and fields: ");
                    foreach (var pf in info.propsFields)
                    {
                        sw.WriteLine(pf);
                    }
                    sw.WriteLine($"Realise Interface: ");
                    foreach (var ri in info.realiseInterface)
                    {
                        sw.WriteLine(ri);
                    }

                }
                Console.WriteLine("Данные успешно сохранены.");
            }
            catch(Exception ex)
            {
                Console.WriteLine($"ошибка при сохранении в файл. {ex.Message}");
            }
        }
        public static T Create<T>() where T : class
        {
            var type = typeof(T);
            var constructors = type.GetConstructors();
            var defConstructor = constructors.FirstOrDefault(c => c.GetParameters().Length == 0);
            return (T)defConstructor.Invoke(null);
        }
    }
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
        public Book() { }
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
    public class Computer
    {
        public string CompModel { get; set; }
        public int CompID { get; protected set; }
        public Computer() { }
        public Computer(string compModel, int compID)
        {
            CompModel = compModel;
            CompID = compID;
        }
        public override string ToString()
        {
            return $"Модель: {CompModel}, ID: {CompID}.";
        }
    }
    public static class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book(1, "Война и мир", "Лев Толстой", "Русский вестник", 1869, "Твердый переплет", 567, 34);
            Computer comp = new Computer("ASUS Vivobook 16 X1605ZA-MB855", 1);
            string myStr = "hello, world!!";
            List<int> myList = new List<int> { 1, 2, 3, 4, 5 };

            string bookClassName = typeof(Book).FullName;
            string compClassName = typeof(Computer).FullName;
            string stringClassName = typeof(string).FullName;
            string listClassName = typeof(List<int>).FullName;

            Console.WriteLine("Info about Book class: ");
            Console.WriteLine($"Assembly Name: {Reflector.GetAssemblyName(bookClassName)}");
            Console.WriteLine($"Public constructors: {Reflector.PublicConstructors(bookClassName)}");
            Console.WriteLine($"Public methods: {string.Join(", ", Reflector.GetPublicMethods(bookClassName))}");
            Console.WriteLine($"Props and fields: {string.Join(", ", Reflector.GetPropsFieldsInfo(bookClassName))}");
            Console.WriteLine($"Realise interface: {string.Join(", ", Reflector.GetRealiseInterface(bookClassName))}");
            Console.WriteLine("Methods Book class by user: ");
            var bookMethods = Reflector.GetMethodsNameByUser(bookClassName, typeof(int));
            foreach(var method in bookMethods)
            {
                Console.Write(method + ". ");
            }
            Console.WriteLine();

            Reflector.InvokeMethod(book, "ToString");
            Console.WriteLine();

            Reflector.WriteToFile("Book.txt", bookClassName);

            Console.WriteLine("\nInfo about Computer class: ");
            Console.WriteLine($"Assembly Name: {Reflector.GetAssemblyName(compClassName)}");
            Console.WriteLine($"Public constructors: {Reflector.PublicConstructors(compClassName)}");
            Console.WriteLine($"Public methods: {string.Join(", ", Reflector.GetPublicMethods(compClassName))}");
            Console.WriteLine($"Props and fields: {string.Join(", ", Reflector.GetPropsFieldsInfo(compClassName))}");
            Console.WriteLine($"Realise interface: {string.Join(", ", Reflector.GetRealiseInterface(compClassName))}");
            Console.WriteLine("Methods Computer class by user: ");
            var compMethods = Reflector.GetMethodsNameByUser(compClassName, typeof(int));
            foreach (var method in compMethods)
            {
                Console.Write(method + ". ");
            }
            Console.WriteLine();

            Reflector.InvokeMethod(comp, "ToString");
            Console.WriteLine();

            Reflector.WriteToFile("Comp.txt", bookClassName);

            Console.WriteLine("\nInfo about String class: ");
            Console.WriteLine($"Assembly Name: {Reflector.GetAssemblyName(stringClassName)}");
            Console.WriteLine($"Public constructors: {Reflector.PublicConstructors(stringClassName)}");
            Console.WriteLine($"Public methods: {string.Join(", ", Reflector.GetPublicMethods(stringClassName))}");
            Console.WriteLine($"Props and fields: {string.Join(", ", Reflector.GetPropsFieldsInfo(stringClassName))}");
            Console.WriteLine($"Realise interface: {string.Join(", ", Reflector.GetRealiseInterface(stringClassName))}");
            Console.WriteLine("Methods String class by user: ");
            var stringMethods = Reflector.GetMethodsNameByUser(stringClassName, typeof(int));
            foreach (var method in stringMethods)
            {
                Console.Write(method + ". ");
            }
            Console.WriteLine();

            Reflector.InvokeMethod(myStr, "GetAssemblyName");
            Console.WriteLine();

            Reflector.WriteToFile("Stringk.txt", bookClassName);

            Console.WriteLine("\nInfo about List<> class: ");
            Console.WriteLine($"Assembly Name: {Reflector.GetAssemblyName(listClassName)}");
            Console.WriteLine($"Public constructors: {Reflector.PublicConstructors(listClassName)}");
            Console.WriteLine($"Public methods: {string.Join(", ", Reflector.GetPublicMethods(listClassName))}");
            Console.WriteLine($"Props and fields: {string.Join(", ", Reflector.GetPropsFieldsInfo(listClassName))}");
            Console.WriteLine($"Realise interface: {string.Join(", ", Reflector.GetRealiseInterface(listClassName))}");
            Console.WriteLine("Methods List<> class by user: ");
            var listMethods = Reflector.GetMethodsNameByUser(listClassName, typeof(int));
            foreach (var method in listMethods)
            {
                Console.Write(method + ". ");
            }
            Console.WriteLine();

            Reflector.InvokeMethod(myList, "PublicConstructors");
            Console.WriteLine();

            Reflector.WriteToFile("List.txt", bookClassName);

            Book book1 = Reflector.Create<Book>();
            Computer comp1 = Reflector.Create<Computer>();

            Console.WriteLine(book1.Author);
            Console.WriteLine(comp1.CompModel);
            Console.WriteLine(book.Author);
            Console.WriteLine(comp.CompModel);
        }
    }
}