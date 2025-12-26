using System;
internal class A
{
    A() { }
    A(String st) { }
    A(int a) { }
    public A(int a, int b) { }
}
static void Main(string[] args)
{
    A obg = new A(5);
} //все констр класс А по умолчанию имеют private и не м.б. вызваны извне