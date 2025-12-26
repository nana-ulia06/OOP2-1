using System;
class Program6
{
    static void Main()
    {
        myFuncChecked();
        myFuncUnhecked();
    }
    static void myFuncChecked()
    {
        try
        {
            checked
            {
                int max = 2147483647;
                max++;
                Console.WriteLine($"Checked {max}");
            }
        } catch (OverflowException e)
        {
            Console.WriteLine(e.Message);
        }
    }
    static void myFuncUnhecked()
    {
        unchecked
        {
            int max = 2147483647;
            max++;
            Console.WriteLine($"Unchecked {max}");
        }
    }
}