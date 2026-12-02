//using System;

//class Program
//{
//    static int Add(int a, int b)
//    {
//        return a + b;
//    }

//    static int Multiply(int a, int b)
//    {
//        return a * b;
//    }

//    static void Main()
//    {
//        Func<int, int, int> f;

//        f = Add;
//        Console.WriteLine("Add = " + f(10, 20));

//        f = Multiply;
//        Console.WriteLine("Multiply = " + f(10, 20));
//    }
//}





//-----------------------------MulticastFunc with GetInvocation with List()------------------------------------------

//using System;

//class Program
//{
//    static int Add(int a, int b)
//    {
//        return a + b;
//    }

//    static int Multiply(int a, int b)
//    {
//        return a * b;
//    }

//    static void Main()
//    {
//        Func<int, int, int> f = Add;
//        f += Multiply;

//        foreach (Func<int, int, int> method in f.GetInvocationList())
//        {
//            Console.WriteLine(method.Method.Name + " = " + method(10, 20));
//        }
//    }
//}
