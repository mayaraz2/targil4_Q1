using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace targil4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Animal[] animals = new Animal[3];
            animals[0] = new Animal("Dani", 3);
            animals[1] = new Dog("Papi", 10);
            animals[2] = new Cat("Kitty", 5);
            for(int i=0;i<animals.Length;i++)
            {
               Console.WriteLine( animals[i].ToString());
                if (animals[i] is Dog)
                {
                    ((Dog)animals[i]).Bark();
                }
                else if(animals[i] is Cat)
                {
                    ((Cat)animals[i]).Purr();
                }
            }

        }
    }
    public class Animal
    {
        string name;
        int age;
        public Animal(string name, int age)
        {
            this.name = name;
            this.age = age;
        }

        public override string ToString()
        {
            return$"the animal name is {this.name} and is age is {this.age}";
        }
    }
    public class Dog:Animal
    {
        public Dog(string  name, int age): base(name,age)
        {
           
        }
        public void Bark()
        {
            Console.WriteLine("bark bark");
        }
    }
    public sealed class Cat : Animal
    {
        public Cat(string name, int age) : base(name, age)
        {
        }
        public void Purr()
        {
            Console.WriteLine("purr purr");
        }
    }

}
