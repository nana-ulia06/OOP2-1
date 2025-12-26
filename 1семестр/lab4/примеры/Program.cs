using System;
/*class A //28
{
    public virtual abstract void m() { } //1
    public virtual void g() { }//2
    public virtual new new void f() { }//3
    public static virtual void h() { }//4
}*/

/*class A //29
{
    public int x = 1;
}
class B : A
{
    public new int x = 2;
    public void m(int a, int b)
    {
        x = a;
        base.x = b;
        Console.Write(x + " " + base.x);
    }
}
class Test
{
    static void Main(string[] args)
    {
        A a = new A();
        B b = new B();
        b.m(3, 4);
    }
} // 3 4 */

/* class A //30
{
    public class B : A
    {
        public override void mA()
        {
            Console.WriteLine("B ");
        }
    }
    public virtual void mA()
    {
        Console.WriteLine("A ");
    }
}
class Prоgrаm
{
    static void Main(string[] args)
    {
        A a = new A();
        A.B b = new A.B();
        a.mA();
        b.mA();
    }
}
// A
// B */

/*public class C1 : M1, M2 { } // 31
public struct S1 : M3, M4 { }; //2) M4 - интерфейс или класс*/

/*class A { } //32
class B : A { }
class C : B { }
class D { }
class Test
{
    static void Main(string[] args)
    {
        A a = new A();
        B b = new B();
        C c = new C();
        D d = new D();
    }
}  // a=b */

/*public abstract class A
{
    public virtual void method()
    { Console.Write("A "); }
}
public class B : A
{
    public override void method()
    { // base.method(); // 1
      // this.method(); // 2
        Console.Write("B ");
    }
}
class Program2
{
    static void Main(string[] args)
    {
        A my = new B();
        my.method();
    }
} //B */

/*public abstract class A //34
{
    public virtual string m() { return "A"; }//1
}
public class B : A
{
    public override new string m() { return "B"; }//2 // this stroke
}
public class C : B
{
    public string m() { return "C"; }//3
}
class Prоgrаm
{
    static void Main(string[] args)
    {
        A ac = new C(); //4
        Console.WriteLine(ac.m());
    }
} */

/*abstract class Student //1 //35
{
    public int Age { get; set; } //2
    public string Name { get; set; } //3
}
static void Main(string[] args)
{
    Student Olga = new Student();//4
}*/

/*class A { } //36
class B : A { }
class C : A { } //1
class Program4
{
    static void Main()
    {
        A one = new B(); //2
        A two = new C(); //3
        one = two; //4
    }
} //ошибок нет тк классы пустые и ничего не выводится*/

/*interface Interface1 //37
{
    void f();
    void g();
}
class A
{
    public void f() { System.Console.WriteLine("F"); }
    public void g() { System.Console.WriteLine("G"); }
}
class B : A, Interface1
{
    new public void g() { System.Console.WriteLine("new G"); }
}
class Program5
{
    static void Main(string[] args)
    {
        //Interface1 obj = new B();
        //obj.g();
        B obj = new B();
        obj.g();
    }
} //new G  */
/*static void Main(string[] args)
{
    string[] str = new string[5];
    try
    {
        str[4] = "anything";
        Console.WriteLine("It's OK");
    }
    catch (IndexOutOfRangeException e)
    {
        Console.WriteLine("IndexOutOfRangeException");
    }
    catch (Exception e)
    {
        Console.WriteLine("Exception");
    }
}*/