using System;

class Program
{
    static void Main(string[] args)
    {
        // Ask the user to enter a number.
        Console.WriteLine("Enter a number to divide by 2:");
        int userNumber = Convert.ToInt32(Console.ReadLine());

        // -------------------------------------------------------------
        // CALL VOID METHOD (Requirement #3)
        // This method prints the result directly.
        // -------------------------------------------------------------
        MathOperations.DivideByTwo(userNumber);

        // -------------------------------------------------------------
        // CALL METHOD WITH OUTPUT PARAMETER (Requirement #4)
        // This method returns the result through an 'out' variable.
        // -------------------------------------------------------------
        MathOperations.DivideByTwo(userNumber, out int outputResult);
        Console.WriteLine("Using output parameter: Half of " + userNumber + " is: " + outputResult);

        // -------------------------------------------------------------
        // CALL OVERLOADED METHOD (Requirement #5)
        // This version accepts a double instead of an int.
        // -------------------------------------------------------------
        MathOperations.DivideByTwo(10.5);

        // Keep the console window open.
        Console.WriteLine("\nPress Enter to exit.");
        Console.ReadLine();
    }
}
