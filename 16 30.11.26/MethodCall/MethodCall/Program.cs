namespace MethodCall
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("Kutsu meetod välja");

            SayHello();
            SayBye();
        }
        static void SayHello()
        {
            Console.WriteLine("hello");
        }
        static void SayBye()
        {
            Console.WriteLine("bye");
        }
    }
}