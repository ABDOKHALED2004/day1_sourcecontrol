using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;

namespace DAY06
{
    internal  abstract class Person

    {
        int id { get; set; }
       private string fullname;
        

        public string Fullname 
        {
            get { return fullname; }
            set { if (!string.IsNullOrWhiteSpace(value))
                    fullname = value;
                    }
        }


        private int age;

        public int Age
        {
            get { return age; }
            set
            {
                if (value > 0)
                    age = value;
                else
                    Console.WriteLine("age must be more than 0 ");

            }
        }
        public abstract void DisplayInfo();

      
        
        
        


    }

}
