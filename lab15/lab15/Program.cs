using lab15;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab15
{
    public class Box
    {
        public int Width { get; }

        public int Height { get; }


        public Box(int width, int height)
        {
            Width = width;
            Height = height;
        }


        public static Box operator +(Box a, Box b)
        {
            return new Box(a.Width + b.Width, a.Height + b.Height);
        }


        public static Box operator *(Box a, int scalar)
        {
            return new Box(a.Width * scalar, a.Height * scalar);
        }


        public static bool operator ==(Box a, Box b)
        {

            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;

            return a.Width == b.Width && a.Height == b.Height;
        }

        public static bool operator !=(Box a, Box b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            if (obj is Box otherBox)
            {
                return this == otherBox;
            }
            return false;
        }
        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + Width.GetHashCode();
                hash = hash * 23 + Height.GetHashCode();
                return hash;
            }
        }
       


        public override string ToString()
        {
            return $"Box ({Width} x {Height})";
        }
    }

    // Inside Main Program:
    public class Program
    {
        public static void Main()
        {
            Box b1 = new Box(3, 4);
            Box b2 = new Box(1, 2);

            Console.WriteLine(b1 + b2);          // Output: Box (4 x 6) 
            Console.WriteLine(b1 * 3);           // Output: Box (9 x 12) 
            Console.WriteLine(b1 == new Box(3, 4)); // Output: True 
            Console.WriteLine(b1 == b2);          // Output: False 
        }
    }

}