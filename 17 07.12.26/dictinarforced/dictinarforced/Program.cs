namespace dictinarforced
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("Hello, World!");

            //var on muutuja
            var domains = new Dictionary<string, string>()
            {
                {"fi", "finland"},
                {"se", "sweden"},
                {"de", "germany"},
                {"fr", "france"},
                {"es", "spain"},
            };

            int i = 0; 

            foreach (var domain in domains)
            {
                i++;
                Console.WriteLine($"{domain.Key} - {domain.Value} - {i}");
            }
            int j = 0;

            foreach (var domain in domains)
            {
                j--;
                Console.WriteLine($"{domain.Key} - {domain.Value} - {j}");
            }
        }
    }
}