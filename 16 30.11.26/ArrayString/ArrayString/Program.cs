using System.Globalization;

namespace ArrayString
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("Hello, World! Tuple");
            Console.WriteLine();

            var cities = Tuple.Create("tallinn", "pariis", "rooma", "london", "helsingi");
            Console.WriteLine("Europa linn: " + cities.Item5);//1-5
            Console.WriteLine("-----------------------------");

            string[] city = { "tallinn", "pariis", "rooma", "london", "helsingi" };
            for (int i = 0; i < city.Length; i++)
            {
                Console.WriteLine("Europa linnad: " + city[i]);
            }
            Console.WriteLine("-----------------------------");

            Console.WriteLine("Euroopa linn: " + city[4]);//1-4
            Console.WriteLine("-----------------------------");

            Random number = new Random();
            int Randomnumber = number.Next(0, 5);
            Console.WriteLine("Euroopa linn: " + city[Randomnumber]);
        }
    }
}