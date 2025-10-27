using System;
class Program
{
    static void Main()
    {
        Console.Write("yek adad zouj vared konid : ");
        string? input = Console.ReadLine();

        int n = Convert.ToInt32(input);

        if (n <= 2 || n % 2 != 0)
        {
            Console.WriteLine("adad baiad zouj va bozorg tar az 2 bashad!");
            return;
        }

        bool found = false;
        Console.WriteLine(":2 adad avali ke bara bar " + n +"hastand");

       
        for (int i = 2; i <= n / 2; i++)
        {
            int p1 = 1;
            int p2 = 1;

            
            for (int k = 2; k * k <= i; k++)
            {
                if (i % k == 0)
                {
                    p1 = 0;
                    break;
                }
            }

            int j = n - i;

            
            for (int k = 2; k * k <= j; k++)
            {
                if (j % k == 0)
                {
                    p2 = 0;
                    break;
                }
            }

            if (p1 == 1 && p2 == 1)
            {
                Console.WriteLine("{0} + {1} = {2}", i, j, n);
                found = true;
            }
        }

        if (!found)
            Console.WriteLine("chenin 2 adad avali peida nashod!");
        Console.ReadKey();
    }

}

