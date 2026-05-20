using System;

namespace ConstructorDemos
{
    class ParameterizedConst
    {
        int number;

        // Parameterized Constructor
        public ParameterizedConst(int n)
        {
            number = n;
            Console.WriteLine("Number is: " + number);
        }

        static void Main(string[] args)
        {
            ParameterizedConst obj1 = new ParameterizedConst(10);
            ParameterizedConst obj2 = new ParameterizedConst(20);

            Console.ReadKey();
        }
    }
}