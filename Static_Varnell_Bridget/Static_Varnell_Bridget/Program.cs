using System;

namespace Static_Varnell_Bridget
{
    class Program
    {
        static void Main(string[] args)
        {
            //Integers
            Console.WriteLine("Interger Methods");
            Console.WriteLine("5 + 3 is " + Calculate.Add(5, 3));
            Console.WriteLine("10 - 4 is " + Calculate.Sub(10, 4));
            Console.WriteLine("6 * 7 is " + Calculate.Mult(6, 7));
            Console.WriteLine("20 / 4 is " + Calculate.Div(20, 4));

            //Floats
            Console.WriteLine("\nFloat Methods");
            Console.WriteLine("5.5 + 3.2 is " + Calculate.Add(5.5f, 3.2f));
            Console.WriteLine("10.5 - 4.3 is " + Calculate.Sub(10.5f, 4.3f));
            Console.WriteLine("6.1 * 7.2 is " + Calculate.Mult(6.1f, 7.2f));
            Console.WriteLine("20 / 4 is " + Calculate.Div(20, 4));

        }
    }
}