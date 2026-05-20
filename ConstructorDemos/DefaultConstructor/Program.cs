using System;

namespace ConstructorDemos
{
    class DefaultConstructor
    {
        int number;

        public DefaultConstructor()
        {
            number = 100;
            Console.WriteLine("Number is: " + number);
        }

        static void Main(string[] args)
        {
            DefaultConstructor obj = new DefaultConstructor();

            Console.ReadKey();
        }
    }
}