using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB10t1
{
    abstract class Shape
    {
        public string ShapeName { get; set; }
        public double Area { get; set; }

        public Shape(string s, double a)
        {
            ShapeName = s;
            Area = a;

        }
        public virtual string ReturnShapeName()
        {
            return ShapeName;
        }

        public double area()
        {

            return Area;
        }
        abstract class Square : Shape
        {
            public Square (string s, int a,double Side) : base(s, a) {
                
            }

            public override string ReturnShapeName(double side)
            {
                Side = side;
                return ShapeName;
            }


        }




        static void Main(string[] args)
        {
        }
    }
}
