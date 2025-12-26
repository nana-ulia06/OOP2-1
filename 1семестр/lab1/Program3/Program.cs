using System;
class Program3
{
    static void Main()
    {
        int[,] array1 = { { 1, 2, 3 }, { 4, 5, 6 } }; //3a
        for (int i=0;i<array1.GetLength(0);i++)
        {
            for (int j=0;j<array1.GetLength(1);j++)
            {
                Console.Write(array1[i, j] + " ");
            }
            Console.WriteLine();
        }

        string[] week = { "monday", "tuesday", "wednesday", "thuesday", "friday", "saturday", "sunday" }; //3b
        int lengthOfWeek = week.Length;
        for (int i = 0;i<week.GetLength(0); i++)
        {
            Console.Write(week[i] + " ");
        }
        Console.WriteLine();
        Console.WriteLine($"length of array: {lengthOfWeek}");
        Console.WriteLine($"input position (0-6): ");
        int userPos = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine($"input day of week: ");
        string userDay = Console.ReadLine();
        week[userPos] = userDay;
        Console.WriteLine("new week: ");
        for (int i = 0; i < week.GetLength(0); i++)
        {
            Console.Write(week[i] + " ");
        }
        Console.WriteLine();

        double[][] array2 = new double[3][]; //3c
        array2[0] = new double[3];
        array2[1] = new double[4];
        array2[2] = new double[2];
        Console.WriteLine($"input members of first stroke of array: ");
        for (int i = 0; i < array2[0].Length; i++)
        {
            Console.Write($"{i+1}: ");
            array2[0][i] = Convert.ToDouble(Console.ReadLine());
        }

        Console.WriteLine($"input members of second stroke of array: ");
        for (int i = 0; i < array2[1].Length; i++)
        {
            Console.Write($"{i + 1}: ");
            array2[1][i] = Convert.ToDouble(Console.ReadLine());
        }

        Console.WriteLine($"input members of third stroke of array: ");
        for (int i = 0; i < array2[2].Length; i++)
        {
            Console.Write($"{i + 1}: ");
            array2[2][i] = Convert.ToDouble(Console.ReadLine());
        }

        Console.WriteLine("array: ");
        for (int i = 0; i < array2.Length; i++)
        {
            for (int j = 0; j < array2[i].Length; j++)
            {
                Console.Write(array2[i][j] + " ");
            }
            Console.WriteLine();
        }

        var array3 = new object[0]; //3d
        var str1 = "lala";
    }
}