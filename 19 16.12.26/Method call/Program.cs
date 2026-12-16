namespace Method_call
{
    internal class Program
    {
        static void Main()
        {
            Counter Counter = new();
            Counter.ShowNumber();
            Console.WriteLine("Hello, World!");
        }
    }
    class Counter
    {
        public int Number = 5;

        public void ShowNumber()
        {
            Console.WriteLine(Number);
        }
    }
}