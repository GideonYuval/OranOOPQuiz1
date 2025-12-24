using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OranOOPQuiz1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //quiz 1
            f1(); //check code
            //f2 (); //check code
            //f3();
            //f4();
            //f5();
            //f14();
            //f15();
            //f6();
            //f7 ();
            //f8 ();
            //f9 ();
            //f10 ();
            //f11 ();

            //quiz 2
            //f12();
            //f13();
            //f16();
            //f17();
            //f32();
            //f33();

        }

        public static void f36()
        {
            B b = new B(2);
            C c = new C(3);
            D d = new D(4);
            Console.WriteLine();
            //Console.WriteLine(c.Foo((C)d, 0));
        }
        public static void f35()
        {
            B b = new B(2);
            C c = new C(3);
            D d = new D(4);
            A a = b;
            Console.WriteLine();
            Console.WriteLine(c.Foo((B)a, 8));
        }

        public static void f34()
        {
            ////what happens here?
            B b = new B(2);
            C c = new C(3);
            D d = new D(4);
            A a = b;
            Console.WriteLine();
            //Console.WriteLine(c.Foo(a , 1));
        }

        public static void f33()
        {
            B b = new B(2);
            C c = new C(3);
            D d = new D(4);
            Console.WriteLine();
            Console.WriteLine(c.Foo(b, 1));//what happens here? ignore prints of constructors
        }
        public static void f32()
        {
            B b = new B(2);
            C c = new C(3);
            D d = new D(4);
            Console.WriteLine();
            ((C)b).Foo(6); //what happens here?
        }

        public static void f31()
        {
            A a = new A(1);
            B b = new B(2);
            C c = new C(3);
            D d = new D(4);
            B bd = new D(5);
            A ac = new C(6);
            Console.WriteLine();
            Console.WriteLine(((C)ac).Foo(c));
        }
        public static void f30()
        {
            A a = new A(1);
            B b = new B(2);
            C c = new C(3);
            D d = new D(4);
            B bd = new D(5);
            A ac = new C(6);
            Console.WriteLine();
            Console.WriteLine(bd.Foo(b, 1));
        }

        public static void f29()
        {
            A a = new A(1);
            B b = new B(2);
            C c = new C(3);
            D d = new D(4);
            B bd = new D(5);
            A ac = new C(6);
            Console.WriteLine();
            Console.WriteLine(bd.Foo(b));
        }

        public static void f28()
        {
            A a = new A(1);
            B b = new B(2);
            C c = new C(3);
            D d = new D(4);
            B bd = new D(5);
            A ac = new C(6);
            Console.WriteLine();
            Console.WriteLine(d.Foo(a));
        }

        public static void f27()
        {
            A a = new A(1);
            B b = new B(2);
            C c = new C(3);
            D d = new D(4);
            B bd = new D(5);
            A ac = new C(6);
            Console.WriteLine();
            Console.WriteLine(c.Foo(5));
        }

        public static void f26()
        {
            C c1 = new C(2);
            D d1 = new D(4, c1);
            Console.WriteLine();
            B b1 = d1;
            Console.WriteLine($"{b1.Foo(b1, 3)}");
        }
        public static void f25()
        {
            B b1 = new B(7);
            C c1 = new C(2);
            D d1 = new D(4, c1);
            Console.WriteLine();
            Console.WriteLine($"{d1.Foo(b1, 3)}");
        }

        public static void f24()
        {
            D d1 = new D(4);
            Console.WriteLine();
            Console.WriteLine($"{d1.Foo(null)}");
        }

        public static void f23()
        {
            B b1 = new B(4);
            Console.WriteLine();
            Console.WriteLine($"{b1.Foo(b1)}");
        }

        public static void f22()
        {
            int x = 5;
            Console.WriteLine(x is Object);
            Console.WriteLine(x is Int32);
        }

        public static void f21()
        {
            B b1 = new B(1);
            Console.WriteLine();
            Console.WriteLine($"{b1.Foo(5)}");
        }

        public static void f20()
        {
            C c1 = new C(2);
            C c2 = new C(2);
            Console.WriteLine();
            Console.WriteLine($"{c1.Foo(c2)}");
        }
        public static void f19()
        {
            C c1 = new C(3);
            Console.WriteLine();
            Console.WriteLine($"{c1.Foo(3)}");
        }

        public static void f18()
        {
            A a1 = new A();
            // B b1 = a1;
        }

        public static void f17()
        {
            B b1 = new B();
            A a1 = (A)b1; //what happens here?
        }

        public static void f16()
        {
            B b1 = new B();
            A a1 = b1; //what happens here?
        }

        public static void f15()
        {
            B b1 = new B();
        }

        public static void f14()
        {
            A a1 = new A();
            A a2 = new A();
        }

        public static void f13()
        {
            A a1 = new B(1);
            Console.WriteLine();
            Console.WriteLine(a1 is A);//what happens here?
        }

        public static void f12()
        {
            A a1 = null;
            Console.WriteLine();
            Console.WriteLine(a1 is A);//what happens here?
        }

        public static void f11()
        {
            Object o1 = new Object();
            Console.WriteLine();
            Console.WriteLine(o1 is A);
        }

        public static void f10()
        {
            A a1 = new A(1);
            Console.WriteLine();
            Console.WriteLine(a1 is Object);
        }

        public static void f9()
        {
            A a1 = new A(1);
            Console.WriteLine();
            Console.WriteLine(a1 is A);
        }

        public static void f8()
        {
            C c1 = new C(2);
            D d2 = new D(3, c1);
        }

        public static void f7()
        {
            D d1 = new D(8);
        }

        public static void f6()
        {
            C c1 = new C(10);
        }

        public static void f5()
        {
            B b1 = new B(6);
        }

        public static void f4()
        {
            A a1 = new A(1);
        }

        public static void f3()
        {
            Console.WriteLine(A.GetCnt());
        }

        public static void f2()
        {
            A a1 = new A(1);
            // Console.WriteLine(a1.GetCnt());
        }

        public static void f1()
        {
            // Console.WriteLine(A.cnt);
        }
    }

    public class A
    {
        protected static int cnt = 0;
        protected int i;

        public static int GetCnt() { return cnt; }

        public A(int i)
        {
            this.i = i;
            cnt++;
            Console.Write($"A{cnt}{this.i},");
        }

        public A() : this(0) { }
    }

    public class B : A
    {
        public B(int i) : base(i + 1)
        {
            Console.Write($"B{cnt}{this.i},");
        }

        public B() { }

        public bool Foo(Object myObject)
        {
            Console.Write($"Foo1-");
            return (myObject is B) && (this.i == ((B)myObject).i);
        }

        public virtual bool Foo(B myB, int num)
        {
            Console.Write($"Foo2-");
            Console.Write($"{this.i + myB.i}-");
            return (this.i + myB.i < num);
        }
    }

    public class C : B
    {
        public C(int i) : base(i)
        {
            Console.Write($"C{cnt}{this.i},");
        }

        public bool Foo(int num)
        {
            Console.Write($"Foo3-");
            return (this.i != num);
        }
    }

    public class D : B
    {
        private C c;
        public D(int i) : base(i * 2)
        {
            Console.Write($"D{cnt}{this.i},");
        }

        public D(int i, C c) : this(i)
        {
            this.c = c;
            Console.Write($"DD{cnt}{this.i},");
        }

        public override bool Foo(B myB, int num)
        {
            Console.Write($"Foo4-{num}-");
            return base.Foo(myB, 20);
        }
    }
}
