using System;

class Division
{
    static void Main(string[] args)
    {
        Console.Write("Enter first number: ");
        double num1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter second number: ");
        double num2 = Convert.ToDouble(Console.ReadLine());

        if (num2 != 0)
        {
            double result = num1 / num2;
            Console.WriteLine("Division Result: " + result);
        }
        else
        {
            Console.WriteLine("Cannot divide by zero.");
        }
    }
