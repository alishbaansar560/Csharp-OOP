using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Collections.Specialized.BitVector32;

namespace lab_3_task_5
{
    internal class Program
    {
        public class Student
        {
            public int Rollnumber;
            public string Name;
            public int Session;
            public string Section;
            public Student()
            {
                int Rollnumber = 0;
                string Name = "unknown";
                int Session = 0;
                string Section = "none";
            }
            public Student(int r, string n)
            {
                Rollnumber = r;
                Name = n;
            }
            public Student(int r, string n, int s)
            {
                Rollnumber = r;
                Name = n;
                Session = s;
            }
            public Student(Student a1)
            {
                Rollnumber = a1.Rollnumber;

                Name = a1.Name;
                Session = a1.Session;
            }
        }
        class testProgram
        {
            static void Main(string[] args)
            {
                Student z1 = new Student(1004,"alishba",2022-2026);
                Student student = new Student(z1);

            }
        }
    }
}
