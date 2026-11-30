namespace ForCircle
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("Hello, World!");

            double radius;
            double thickness = 0.4;
            char symbol = '*';

            do
            {
                Console.WriteLine("Enter radius: ");
                if (!double.TryParse(Console.ReadLine(), out radius) || radius <= 0)
                {
                    Console.WriteLine("Radius must be positive number");
                }
            } while (radius <= 0);

            Console.WriteLine();
            double rin = radius - thickness, rout = radius + thickness;

            for (double y = radius; y >= -radius; --y)
            {
                for (double x = -radius; x < rout; x += 0.5)
                {
                    double value = x * x + y * y;
                    if (value >= rin * rin && value <= rout * rout)
                    {
                        Console.Write(symbol);
                    }
                    else
                    {
                        Console.Write(" ");
                    }
                }
                Console.WriteLine();
            }

            double ümbermõõt = 2 * Math.PI * radius;
            Console.WriteLine("Ringi ümbermõõt on: " + ümbermõõt + "cm");

            double pindala = Math.PI * (radius * radius);
            Console.WriteLine("Ringi pindala on: " + pindala + "cm");
            Console.ReadKey();
        }
    }
}