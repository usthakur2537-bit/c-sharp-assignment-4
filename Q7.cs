//using System;

//class Program
//{
//    delegate void MyDelegate();

//    static void Method1()
//    {
//        Console.WriteLine("Method 1 executed");
//    }

//    static void Method2()
//    {
//        Console.WriteLine("Method 2 executed");
//    }

//    static void Method3()
//    {
//        Console.WriteLine("Method 3 executed");
//    }

//    static void Main()
//    {
//        MyDelegate d = Method1;
//        d += Method2;
//        d += Method3;

//        foreach (MyDelegate method in d.GetInvocationList())
//        {
//            Console.WriteLine(method.Method.Name);
//            method();
//        }
//    }
//}
