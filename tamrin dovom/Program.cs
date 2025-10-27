using System;

Console.Write("adad khod ra vared konid :");
string? input = Console.ReadLine();

int n = Convert.ToInt32(input);

if (n % 2 == 0)
{
    Console.WriteLine(n + " adadi zouj ast");
}
else
{
    Console.WriteLine(n + " adadi fard ast");
}
Console.ReadKey();