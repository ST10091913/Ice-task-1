using System;

namespace Exercise1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //  an integer variable
            int number = 10;

          
            unsafe
            {
                // Microsoft learn,2025
                int* ptr = &number;

                Console.WriteLine("Initial value:");
                Console.WriteLine("Variable: {0}", number);
                Console.WriteLine("Dereferenced pointer: {0}", *ptr);

                // Modify 
                *ptr = 25;

                Console.WriteLine("\nAfter modification via pointer:");
                Console.WriteLine("Variable: {0}", number);
                Console.WriteLine("Dereferenced pointer: {0}", *ptr);
            }
        }
    }
}

//Microsoft learn,2025 Unsafe code, pointers to data, and function pointers - C#, 06 Febry=uary 2025, [online] available at:https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/unsafe-code
