using System;

namespace ConstructorDemos
{
    internal class Person
    {
        string name;
        int age;
        public Person()
        {
            name = "unknown";
            age = 0;
        }

        public void showDetails()
        {
            Console.WriteLine("Name: " + this.name + "Age: " + this.age);
        }
        static void Main(string[] args)
        {
            Person myObj = new Person();
            myObj.showDetails();
        }
    }
}
