using System;

namespace CopyConstructor
{
    internal class Program
    {
        public string Name {  get; set; }
        public int Age {  get; set; }
        public Program(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public Program(Program previoudPerson)
        {
            Name = previoudPerson.Name;
            Age = previoudPerson.Age;
        }
        static void Main(string[] args)
        {
            Program obj = new Program("Alice", 30);
            Program obj2 = new Program(obj);
            Console.WriteLine(obj2.Name);
        }
    }
}
