using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAY06
{
    internal class Professor : Person,ITeacher
    {
        public int salary { get; set; }
        public string department { get; set; }

        public override void DisplayInfo()
        {
            Console.WriteLine($"prof your name is : {Fullname} and your age is {Age} salary is {salary}, and your department is {department}");
        }
        public  void TeachCourse(string courseName)
        {
            Console.WriteLine($" PROF TEACH  {courseName} NOW ");
        }

    }
}
