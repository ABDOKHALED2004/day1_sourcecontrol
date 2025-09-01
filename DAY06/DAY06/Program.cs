using DAY06;
using System;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student("CS",3.5);
            s1.Fullname = "ahmed";
            s1.Age = 30;    
           
           
            Professor p1 = new Professor();
            p1.salary = 3000;
            p1.department = "programming";
            p1.Fullname = "abdo";
            p1.Age = 40;
            p1.DisplayInfo();
            p1.TeachCourse("C#");
            s1.DisplayInfo();
            s1.RegisterCourse("programing 3 ");
            s1.RegisterCourse("c#", 3000);



        }
    }
}