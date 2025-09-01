using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAY06
{
    internal interface ITeacher
    {
        public  void TeachCourse(string courseName)
        {
            Console.WriteLine($"course name is {courseName}");
        }
    }
}
