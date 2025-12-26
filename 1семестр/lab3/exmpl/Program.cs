using System;
 namespace exmpl
{
    class Gen<T, G>
    {
        G ob;
        T bo;
        public Gen(G o) { ob = o;}
        public T GetOb() { return bo; } // тут
    }
    class A { }
    class В : A { }
    class С { }
    class Test<T> where T : A { }

}