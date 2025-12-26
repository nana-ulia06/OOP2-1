using System;

class Program1
{
    static void Main()
    {
        //1a
        bool boolPerem = true;
        byte bytePerem = 255; //0-255
        sbyte sbytePerem = -123; //-128-127
        char charPerem = 'a';
        decimal decimalPerem = 1.5m; //
        double doublePerem = 12.3;
        float floatPerem = 1.5f;
        int intPerem = 15;
        uint uintPerem = 47367; //0 to 4,294,967,295
        long longPerem = -948793793795; //-9,223,372,036,854,775,808 to 9,223,372,036,854,775,807
        ulong ulongPerem = 2847279879; //0 to 18,446,744,073,709,551,615
        short shortPerem = 345; //-32768 to 32767
        ushort ushortPerem = 65000; //0 to 65535

        Console.WriteLine($"bool: {boolPerem}");
        Console.WriteLine($"byte {bytePerem}");
        Console.WriteLine($"sbyte {sbytePerem}");
        Console.WriteLine($"char {charPerem}");
        Console.WriteLine($"demical {decimalPerem}");
        Console.WriteLine($"double {doublePerem}");
        Console.WriteLine($"float {floatPerem}");
        Console.WriteLine($"int {intPerem}");
        Console.WriteLine($"uint {uintPerem}");
        Console.WriteLine($"long {longPerem}");
        Console.WriteLine($"ulong {ulongPerem}");
        Console.WriteLine($"short {shortPerem}");
        Console.WriteLine($"ushort {ushortPerem}");

        // float, long, short, ulong, ushort
        Console.WriteLine($"input bool: ");
        bool userBool = Convert.ToBoolean(Console.ReadLine());
        Console.WriteLine($"{userBool}");

        Console.WriteLine($"input byte: ");
        byte userByte = Convert.ToByte(Console.ReadLine());
        Console.WriteLine($"{userByte}");

        Console.WriteLine($"input sbyte: ");
        sbyte userSByte = Convert.ToSByte(Console.ReadLine());
        Console.WriteLine($"{userSByte}");

        Console.WriteLine($"input char: ");
        char userChar = Convert.ToChar(Console.ReadLine());
        Console.WriteLine($"{userChar}");

        Console.WriteLine($"input decimal: ");
        decimal userDem = Convert.ToDecimal(Console.ReadLine());
        Console.WriteLine($"{userDem}");

        Console.WriteLine($"input double: ");
        double userDouble = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine($"{userDouble}");

        Console.WriteLine($"input int: ");
        int userInt = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine($"{userInt}");

        Console.WriteLine($"input uint: ");
        uint userUint = Convert.ToUInt32(Console.ReadLine());
        Console.WriteLine($"{userUint}");

        Console.WriteLine($"input float: ");
        float userFloat = Convert.ToSingle(Console.ReadLine());
        Console.WriteLine($"{userFloat}");

        Console.WriteLine($"input long: ");
        long userLong = Convert.ToInt64(Console.ReadLine());
        Console.WriteLine($"{userLong}");

        Console.WriteLine($"input ulong: ");
        ulong userUlong = Convert.ToUInt64(Console.ReadLine());
        Console.WriteLine($"{userUlong}");

        Console.WriteLine($"input short: ");
        short userShort = Convert.ToInt16(Console.ReadLine());
        Console.WriteLine($"{userShort}");

        Console.WriteLine($"input ushort: ");
        ushort userUshort = Convert.ToUInt16(Console.ReadLine());
        Console.WriteLine($"{userUshort}");

        //1b
        int intVal = 10; //неявное приведение
        double doubleVal = intVal;
        Console.WriteLine($"{doubleVal}");

        float floatVal = 9.5f;
        double anotherDoubleVal = floatVal;
        Console.WriteLine($"{anotherDoubleVal}");

        char charVal = 'A';
        int intFromChar = charVal;
        Console.WriteLine($"{intFromChar}");

        ushort ushortVal = 30000;
        int intFromUShort = ushortVal;
        Console.WriteLine($"{intFromUShort}");

        byte byteVal = 100;
        int intFromByte = byteVal;
        Console.WriteLine($"{intFromByte}");

        double doubleValue = 9.78; //явное приведение
        int intValue = (int)doubleValue;
        Console.WriteLine($"{intValue}");

        float floatV = 12.9f;
        int intFromFl = (int)floatV;
        Console.WriteLine($"{intFromFl}");

        long longV = 1332778279;
        int intFromLong = (int)longV;
        Console.WriteLine($"{intFromLong}");

        object obj = "Hello!";
        string strObj = (string)obj;
        Console.WriteLine($"{strObj}");

        byte byteV = 123;
        long longFromByte = (long)byteV;
        Console.WriteLine($"{longFromByte}");

        //1c
        int i = 12; //boxing - unboxing
        object o = i;
        int j = (int)o;
        Console.WriteLine(o);
        Console.WriteLine(j);

        byte by = 230;
        object By = by;
        byte te = (byte)By;
        Console.WriteLine(By);
        Console.WriteLine(te);

        var nana = "ulia"; //1d
        Console.WriteLine(nana);

        int? nullValue = null; //1e
        int nV = nullValue ?? -1;  // оператор "слияния с null", который возвращает
                                   // значение слева, если оно не равно null
        Console.WriteLine(nullValue);
        Console.WriteLine($"nV is {nV}");

        var bob = "zhulik"; //1f
        var zhulik = 15;
    }
}