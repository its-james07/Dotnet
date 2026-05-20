using System;
namespace StaticConstructor
{
    internal class Program
    {
        static Program()
        {
            Console.WriteLine("Hello from static constructor");
        }
        static void Main(string[] args)
        {
            Program obj = new Program();
            Program obj2 = new Program();
        }
    }
}
