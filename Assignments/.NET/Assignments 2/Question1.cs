using System;
using System.Runtime.CompilerServices;
namespace Assignment2
{
    public class Student
    {
        public int RollNo;
        private string name;
        private int marks;


        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                name = value;
            }
        }

        public int Marks
        {
            get
            {
                return marks;
            }
            set
            {
                if(value < 0 || value > 100)
                {
                    throw new ArgumentException("Marks must be in range of 0 to 100");
                }
                marks = value;
            }
        }

        public Student(int rollNo, string name, int marks)
        {
            this.RollNo = rollNo;
            this.Name = name;
            this.Marks = marks;
        }

        public string Grade
        {
            get
            {
                if (Marks >= 90)
                {
                    return "A";
                }
                else if (Marks < 90 && Marks > 75)
                {
                    return "B";
                }
                else if (Marks <= 75 && Marks >= 60)
                {
                    return "C";
                }
                else
                {
                    return "Fail";
                }
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student(6, "Rossy", 96);
            Console.WriteLine($"Name: {s1.Name} Roll No:{s1.RollNo} Marks: {s1.Marks} Grade: {s1.Grade}");
        }
    }
}
