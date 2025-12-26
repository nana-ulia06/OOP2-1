using System;
class Program
{
    static void Main(string[] args)
    {
        var age = 15;
        Type ageType = age.GetType();
        Console.WriteLine(ageType);
    }
} //будет выведено System.Int32