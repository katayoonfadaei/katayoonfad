using System;

namespace program1
{    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}");
        }
    }

    public class Attributes
    {
        public string Hobby { get; set; }
        public string Skill { get; set; }

        public Attributes(string hobby, string skill)
        {
            Hobby = hobby;
            Skill = skill;
        }

        public void ShowAttributes()
        {
            Console.WriteLine($"Hobby: {Hobby}, Skill: {Skill}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Person student = new Person("katayoon", 18);
            student.ShowInfo();

            Attributes attr = new Attributes("Reading", "Coding");
            attr.ShowAttributes();

            Console.WriteLine("Program finished successfully!");
            Console.ReadLine();
        }
    }
}
