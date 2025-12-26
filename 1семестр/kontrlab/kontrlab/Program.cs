using System;
using System.Reflection.Metadata.Ecma335;
namespace kontrlab
{
    public class Computer : IComparable<Computer>
    {
        public string processor;
        public string ram;
        public int price;
        public Computer(string Processor, string Ram, int Price)
        {
            processor = Processor;
            ram = Ram;
            price = Price;
        }
        public int CompareTo(Computer other)
        {
            Console.WriteLine("Result of compare: ");
            if (price > other.price)
            {
                Console.WriteLine("comp1.price > comp2.price");
            }
            if (price < other.price)
            {
                Console.WriteLine("comp1.price < comp2.price");
            }
            if (price == other.price)
            {
                Console.WriteLine("comp1.price = comp2.price");
            }
            return price.CompareTo(other.price);
        }
        public override string ToString()
        {
            return $"Computer's params: {this.processor}, {this.ram}, {this.price}.";
        }
    }
    public enum Week
    {
        monday,
        tuesday,
        wednesday,
        thursday,
        friday,
        saturday,
        sunday
    };
    public class Program
    {
        static void Main()
        {
            //1a
            Week[] week = (Week[])Enum.GetValues(typeof(Week));
            foreach (var w in week)
            {
                Console.WriteLine(w);
            }
            Console.WriteLine();

            //1b
            int[] arr = { 1, 2, 3, 4, 5, 6 };
            int sum = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                sum += arr[i];
                Console.WriteLine(sum);
            }
            Console.WriteLine();

            //2
            Computer comp1 = new Computer("proc1", "ram1", 456);
            Computer comp2 = new Computer("proc2", "ram2", 456);

            Console.WriteLine();
            Console.WriteLine(comp1);
            Console.WriteLine(comp2);
            Console.WriteLine();

            comp1.CompareTo(comp2);
        }
    }
}