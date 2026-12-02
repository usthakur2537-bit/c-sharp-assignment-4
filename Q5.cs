//using System;

//class Program
//{
//    delegate void NotifyDelegate(string message);

//    static void Email(string message)
//    {
//        Console.WriteLine("Email: " + message);
//    }

//    static void SMS(string message)
//    {
//        Console.WriteLine("SMS: " + message);
//    }

//    static void WhatsApp(string message)
//    {
//        Console.WriteLine("WhatsApp: " + message);
//    }

//    static void Main()
//    {
//        NotifyDelegate notify = Email;

//        notify += SMS;
//        notify += WhatsApp;

//        notify("Meeting at 10 AM");
//    }
//}