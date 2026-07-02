using System;
namespace Session2
{
    class Task8
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a positive whole number N: ");
            int n8 = int.Parse(Console.ReadLine());
            int evenSum = 0;
            for (int i = 1; i <= n8; i++)
            {
                if (i % 2 == 0)
                {
                    evenSum = evenSum + i;
                }
            }
            Console.WriteLine("The sum of even numbers from 1 to " + n8 + " is: " + evenSum);
        }
    }
}