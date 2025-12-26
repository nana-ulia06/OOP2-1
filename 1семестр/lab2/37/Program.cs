using System;
class Points
{
    public readonly int a = 10;
    public static readonly Int32 b = new Int32();
    public static string c = "New";
    public Points()
    {
        c = "Method"; //1
        a = 20; //2
        b = 30; //3
    }
} // b, тк присваивание значений доступному только для чтения статич. полю
// допускается только в статич. констр. и в инициализаторе переменных