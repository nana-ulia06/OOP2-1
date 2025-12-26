using System;
using System.Runtime.InteropServices;
namespace kr1
{
    public class Point : IComparable<Point>
    {
        public int x;
        public int y;
        public int z;
        public Point(int X, int Y, int Z)
        {
            x = X;
            x = Y;
            z = Z;
        }
        public static Point operator +(Point p1, Point p2)
        {
            return new Point(p1.x + p2.x, p1.y + p2.y, p1.z + p2.z);
        }
        public static Point operator -(Point p1, Point p2)
        {
            return new Point(p2.x - p1.x, p2.y - p1.y, p2.z - p1.z);
        }
        public int CompareTo(Point other)
        {
            if (other == null) return 1;

            if (this.x != other.x) return this.x.CompareTo(other.x);
            if (this.y != other.y) return this.y.CompareTo(other.y);
            else this.z.CompareTo(other.z);
        }
        public override string ToString()
        {
            return $"Point ({x}, {y}, {z})";
        }
    }
    public class Program
    {
        static void Main()
        {
            Console.WriteLine("input two numbers: ");
            Console.WriteLine("first: ");
            string? first = Console.ReadLine();
            Console.WriteLine("second: ");
            string? second = Console.ReadLine();

            int.TryParse(first, out int fir);
            int.TryParse(second, out int sec);
            int result = fir + sec;
            Console.WriteLine(result);

            string[,] stringArray =
            {
                {"hello", "world" },
                {"monday", "tuesday" }
            };

            for (int i =0;i<stringArray.GetLength(0);i++)
            {
                for (int j = 0; j<stringArray.GetLength(1);j++)
                {
                    Console.Write(stringArray[i, j]);
                }
                Console.WriteLine();
            }

            Point point1 = new Point(1, 2, 3);
            Point point2 = new Point(4, 5, 6);

            Point sum = point1 + point2;
            Point diff = point2 - point1;
            Console.WriteLine(point1);
            Console.WriteLine(point2);
            Console.WriteLine(sum);
            Console.WriteLine(diff);
        }
    }
}