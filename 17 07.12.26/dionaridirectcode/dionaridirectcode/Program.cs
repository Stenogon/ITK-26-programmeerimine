namespace dionaridirectcode
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("Hello, World!");

            var countries = new Dictionary<string, string>()
            {
                {"fi", "finland"},
                {"se", "sweden"},
                {"de", "germany"},
                {"fr", "france"},
                {"es", "spain"},
            };

            Console.WriteLine("sisesta riigikood");
            string code = Console.ReadLine();

            if (countries.ContainsKey(code))
            {
                Console.WriteLine("Riik on: " + countries[code]);
            }
            else
            {
                Console.WriteLine("sellist riiki pole!");
            }
        }
    }
}