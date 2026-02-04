
using System;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var svc = new Class1();

            // Based on your sample data
            DateTime start = new DateTime(2021, 1, 1);
            DateTime end = new DateTime(2022, 12, 31);

            svc.GetTransactions(start, end);

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
