using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab10
{
    public abstract class Shape
    {
        public abstract string ReturnShapeName();
        public abstract double Area();
    }


    public class Square : Shape
    {
        public double Side { get; set; }


        public Square(double side)
        {
            Side = side;
        }

        public override string ReturnShapeName() => "Square";
        public override double Area() => Side * Side;
    }


    public class Triangle : Shape
    {
        public double a, b, c;

        public Triangle(double sideA, double sideB, double sideC)
        {
            a = sideA;
            b = sideB;
            c = sideC;
        }

        public override string ReturnShapeName() => "Triangle";

        public override double Area()
        {
            double s = (a + b + c) / 2;
            return Math.Sqrt(s * (s - a) * (s - b) * (s - c));
        }
    }


    class ShapeTest
    {
        static void Main()
        {
           List<Shape> shapes = new List<Shape>(); 

          shapes.Add(new Square(30)); 
         shapes.Add(new Square(15)); 
         shapes.Add(new Triangle(30, 10, 29)); 
    shapes.Add(new Triangle(5, 12, 13)); 

        foreach (Shape s in shapes)
            {
                Console.WriteLine(s.ReturnShapeName() + " Area = " + s.Area());
            }
        }
    }
}