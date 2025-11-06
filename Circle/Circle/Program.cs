using System;

class Circle
{
    // Declare a constant variable named PI
    public const float PI = 3.14f;
}

class Program
{
    static void Main()
    {
        // Try to print the constant value
        Console.WriteLine("Value of PI: " + Circle.PI);
        Circle.PI = 3.14159f;
    }
}
