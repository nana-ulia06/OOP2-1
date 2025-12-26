using System;
class Program4
{
    static void Main()
    {
        (int, string, char, string, ulong) cortege = (10, "lala", 'k', "alice", 1897398793); //4a

        Console.WriteLine(cortege); //4b
        Console.WriteLine($"{cortege.Item1}, {cortege.Item3}, {cortege.Item4}");

        var (num, text1, letter, text2, ulongNum) = cortege; //4c
        Console.WriteLine(num); // полная распаковка
        Console.WriteLine(text1);
        Console.WriteLine(letter);
        Console.WriteLine(text2);
        Console.WriteLine(ulongNum);

        var (_, _, ignoredLetter, _, ignoredUlongNum) = cortege; // частичная распаковка
        Console.WriteLine("Частичная распаковка (игнорирование):");
        Console.WriteLine($"Ignored Character: {ignoredLetter}");
        Console.WriteLine($"Ignored ULong: {ignoredUlongNum}");
        Console.WriteLine();

        var cort1 = (1, "mommy", 'k', 34.1); //4d
        var cort2 = (15, "daddy", 'a', 3.14);
        Console.WriteLine($"Сравнение кортежей {cort1} и {cort2} ");
        if (cort1 == cort2)
        {
            Console.WriteLine("Кортежи равны");
        } else
        {
            Console.WriteLine("Кортежи не равны");
        }
    }
}