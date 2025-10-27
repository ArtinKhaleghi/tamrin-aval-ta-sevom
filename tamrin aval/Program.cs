using System;
namespace math
{
    class Program
    {
        static void Main()
        {
            Console.Write("enter a number :");
            string? input = Console.ReadLine();
           
                int n = Convert.ToInt32(input);

                if (n < 2)
                {
                    Console.WriteLine("adad aval nist");
                    return;

                }

                int p = 1;

                for (int i = 2; i * i <= n; i++)
                {

                    if (n % i == 0)
                    {
                        p = 0;
                        break;
                    }
                }

                if (p == 1)
                { Console.WriteLine("adad aval ast" + n); }


                else
                { Console.WriteLine("adad aval nist" + n); }

                Console.ReadKey();
            
        }
    }
}