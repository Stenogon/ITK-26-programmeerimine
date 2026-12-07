using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace Meelodicall
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("Hello, World!");

            int number = int.Parse(Console.ReadLine());

            if (number == 1)
            {
                Console.WriteLine();
                for (int i = 1; i < 6; i++)
                {
                    Console.WriteLine(i);
                }
            }
            else if (number == 2)
            {
                int j = 1;
                Console.WriteLine();
                while (j != 6)
                {
                    Console.WriteLine(j);
                    j++;
                }
            }
            else if (number == 3)
            {
                Console.WriteLine();
                Console.WriteLine("anna liitmisst numbrid");
                int number1 = int.Parse(Console.ReadLine());
                Console.WriteLine();
                Console.WriteLine("anna teist liitmisst numbrid");
                int number2 = int.Parse(Console.ReadLine());
                Console.WriteLine();
                Console.WriteLine(number2 + number1);
            }
            else if (number == 4)
            {
                Console.WriteLine("how old are you?");
                string age = Console.ReadLine();
                Console.WriteLine("youre age is: " + age);
            }
            else;
            {
                Console.WriteLine("sellist ülesannet pole!");
            }
        }
    }
}