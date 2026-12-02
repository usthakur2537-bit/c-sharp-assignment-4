//using System;

//class Program
//{
//    delegate double SalaryDelegate(double basic);

//    static double BasicSalary(double basic)
//    {
//        return basic;
//    }

//    static double HRA(double basic)
//    {
//        return basic * 0.20;
//    }

//    static double DA(double basic)
//    {
//        return basic * 0.10;
//    }

//    static double Bonus(double basic)
//    {
//        return basic * 0.15;
//    }

//    static void Main()
//    {
//        double basic = 50000;

//        SalaryDelegate d = BasicSalary;
//        d += HRA;
//        d += DA;
//        d += Bonus;

//        foreach (SalaryDelegate method in d.GetInvocationList())
//        {
//            Console.WriteLine(method.Method.Name + " = " + method(basic));
//        }
//    }
//}
