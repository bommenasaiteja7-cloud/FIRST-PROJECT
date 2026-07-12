using System;

class Program
{
    static void Main()
    {
        int a = 5;
        int b = 10;

        Console.WriteLine("Before Swap:");
        Console.WriteLine("a = " + a);
        Console.WriteLine("b = " + b);

        int temp = a;
        a = b;
        b = temp;

        Console.WriteLine("After Swap:");
        Console.WriteLine("a = " + a);
        Console.WriteLine("b = " + b);
    }
}