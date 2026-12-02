using System;

class Program
{
    static bool IsEven(int n)
    {
        return n % 2 == 0;
    }

    static bool IsPositive(int n)
    {
        return n > 0;
    }

    static bool GreaterThan100(int n)
    {
        return n > 100;
    }

    static void Main()
    {
        Predicate<int> p = IsEven;
        p += IsPositive;
        p += GreaterThan100;

        int number = 120;

        foreach (Predicate<int> method in p.GetInvocationList())
        {
            Console.WriteLine(
                method.Method.Name + " = " + method(number)
            );
        }
    }
}
