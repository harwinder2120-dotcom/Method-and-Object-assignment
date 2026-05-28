using System;

// This static class contains methods that perform math operations.
// Declaring it static means it cannot be instantiated.
public static class MathOperations
{
    // -------------------------------------------------------------
    // VOID METHOD (Requirement #1)
    // This method takes an integer, divides it by 2, and outputs
    // the result to the screen. It does not return a value.
    // -------------------------------------------------------------
    public static void DivideByTwo(int number)
    {
        int result = number / 2;   // Divide the number by 2
        Console.WriteLine("Half of " + number + " is: " + result);
    }

    // -------------------------------------------------------------
    // METHOD WITH OUTPUT PARAMETERS (Requirement #4)
    // This version uses an 'out' parameter to return the result.
    // -------------------------------------------------------------
    public static void DivideByTwo(int number, out int result)
    {
        result = number / 2;   // Assign the divided value to the output parameter
    }

    // -------------------------------------------------------------
    // OVERLOADED METHOD (Requirement #5)
    // Same method name, different parameter type (double).
    // -------------------------------------------------------------
    public static void DivideByTwo(double number)
    {
        double result = number / 2;   // Divide the double by 2
        Console.WriteLine("Half of " + number + " is: " + result);
    }
}
