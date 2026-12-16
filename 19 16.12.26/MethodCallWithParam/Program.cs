using System.Security.Cryptography.X509Certificates;

namespace MethodCallWithParam
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("Hello, World!");

            Program pro = new();

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.WriteLine(pro.Intro("Peeter", 36));
            }
            else if (choice == "2")
            {
                int number1 = int.Parse(Console.ReadLine());
                int number2 = int.Parse(Console.ReadLine());

                Console.WriteLine(pro.Adding("kahe numbri liitmisel said: ", number1, number2));
            }
            else
            {
                Console.WriteLine("fuck you!!!");
            }
        }
        public string Intro(string name, int age)
        {
            return $"Minu nimi on {name} ja vanus on {age}";
        }

        public int Adding(int nr1, int nr2)
        {
            return nr1 + nr2;
        }
    }
}