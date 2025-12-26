using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

class Program5
{
    static void Main()
    {
        int[] arr = { 1, 2, 3, 4, 5 };
        string str = "i love my mom";

        var result = myFunc(arr, str);
        Console.WriteLine($"max: {result.max}, min: {result.min}," +
            $" sum: {result.sum}, first letter: {result.firLet}");

        static (int max, int min, int sum, char firLet) myFunc(int[] arr, string str)
        {
            int max = arr[0];
            int min = arr[0];
            int sum = 0;

            foreach (int i in arr)
            {
                sum += i;
                if (i>max)
                {
                    max = i;
                }
                if (i < max)
                {
                    min = i;
                }
            }
            char firLet = str[0];
            return (max, min, sum, firLet);
        }
    } 
}