using System;
class A
{
    static A() { Console.WriteLine("A static "); }
    public A() { Console.WriteLine("A "); }
}
class Program
{
    static void Main()
    {
        new A();
    }
} // A static
//   A 