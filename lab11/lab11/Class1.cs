using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab11
{
  
        public class Student
        {
            public string FullName { get; set; }
            public string RollNumber { get; set; }
            public string Email { get; set; }
            public string Department { get; set; }
            public string Gender { get; set; }
            public string Courses { get; set; }

            public string GetDetails()
            {
                return $"Name: {FullName}\nRoll: {RollNumber}\nEmail: {Email}\nDept: {Department}\nGender: {Gender}\nCourses: {Courses}";
            }
        }
    }

