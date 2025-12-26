using System;
using System.Text;

class Program2
{
    static void Main()
    {
        string str1 = "hello"; //2a
        string str2 = "aommmmemem";
        int sravn = string.Compare(str1, str2);
        if (sravn < 0)
        {
            Console.WriteLine("Строка str1 перед строкой str2");
        } else if (sravn > 0)
        {
            Console.WriteLine("Строка str1 стоит после строки str2");
        } else
        {
            Console.WriteLine("Строки str1 и str2 идентичны");
        }

        string str3 = "dad"; //2b
        string str4 = "brother";
        string str5 = "sister mom love";
        Console.WriteLine($"{str3} {str4} {str5}"); //
        string scepl = string.Concat(str3, str4, str5);
        Console.WriteLine(scepl);
        string copy = string.Copy(str4);
        Console.WriteLine(copy);
        string sub = str5.Substring(5, 7);
        Console.WriteLine(sub);
        string[] dels = str5.Split();
        foreach (string del in dels )
        {
            Console.WriteLine(del);
        }
        str5 = str5.Insert(6, str3);
        Console.WriteLine(str5);
        int ind = str4.Length - 2;
        str4 = str4.Remove(ind);
        Console.WriteLine(str4);

        string emptyStr = string.Empty; //2c
        string nullStr = null;
        Console.WriteLine("Проверка пустой строки:");
        Console.WriteLine($"{string.IsNullOrEmpty(emptyStr)}");
        Console.WriteLine("Проверка строки со значением null:");
        Console.WriteLine($"{string.IsNullOrEmpty(nullStr)}");
        string str6 = "lala";
        string newStr = string.Concat(nullStr, str6);
        Console.WriteLine(newStr);
        StringBuilder sb = new StringBuilder("hello, world"); //2d
        sb.Remove(3, 3);
        Console.WriteLine(sb);
        sb.Insert(0, str6);
        Console.WriteLine(sb);
        sb.AppendFormat(str6);
        Console.WriteLine(sb);
    }
}