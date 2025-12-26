using System;
internal class A
{
    public A() { } //1
    public int A() { } //2
    public A(int someI) { } //3
    public A(A somA) { } //4

    //2 конструктор задан неправильно, тк этот метод имеет возвращаемый
    // тип инт, что делает его обычным методом, а не конструтктором
}