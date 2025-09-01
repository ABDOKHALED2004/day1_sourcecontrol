using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAY06
{
    internal class Student :Person
    {
        public string major;
        public double gpa;
        public Student (string major, double gpa)
        {
            this.major = major;
            this.gpa = gpa;
        }
        public override void DisplayInfo()
        {
            Console.WriteLine($" student name is {Fullname} and his age is {Age} major for student is {major},and GPA is {gpa}");
        }
        public  void RegisterCourse(string courseName)
        {
            Console.WriteLine($"course about {courseName} registered");
        }
        public  void RegisterCourse(string courseName , int credits)
        {
            Console.WriteLine($"course about {courseName} registered thats credits is {credits}");
        }

    }
}
