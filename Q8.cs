//using System;

//class Program
//{
//    static void Print(string name)
//    {
//        Console.WriteLine("Hello " + name);
//    }

//    static void Main()
//    {
//        Action<string> a = Print;

//        a("Raj");
//    }
//}


//--------------------------------- Multicast Action----------------------------------------------------



//using System;

//class Program
//{
//    static void Display(string name)
//    {
//        Console.WriteLine("Hello " + name);
//    }

//    static void Welcome(string name)
//    {
//        Console.WriteLine("Welcome " + name);
//    }

//    static void ThankYou(string name)
//    {
//        Console.WriteLine("Thank you " + name);
//    }

//    static void Main()
//    {
//        Action<string> action = Display;

//        action += Welcome;
//        action += ThankYou;

//        action("Raj");
//    }
//}