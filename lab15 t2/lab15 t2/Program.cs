using lab15_t2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab15_t2
{

    public class Vector3D
    {
        public double X { get; }

        public double Y { get; }

        public double Z { get; }


        public Vector3D(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }


        public static Vector3D operator +(Vector3D a, Vector3D b)
        {
            return new Vector3D(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        }

        public static Vector3D operator -(Vector3D a, Vector3D b)
        {
            return new Vector3D(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        }
        public static Vector3D operator *(Vector3D v, double s)
        {
            return new Vector3D(v.X * s, v.Y * s, v.Z * s);
        }

        public static Vector3D operator *(double s, Vector3D v)
        {
            return v * s; // One overload calls the other to prevent redundancy [cite: 89]
        }


        public static Vector3D operator -(Vector3D v)
        {
            return new Vector3D(-v.X, -v.Y, -v.Z);
        }

        public static double operator *(Vector3D a, Vector3D b)
        {
            return (a.X * b.X) + (a.Y * b.Y) + (a.Z * b.Z);
        }

        public static bool operator ==(Vector3D a, Vector3D b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;

            return a.X == b.X && a.Y == b.Y && a.Z == b.Z;
        }

        public static bool operator !=(Vector3D a, Vector3D b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            if (obj is null) return false;
            if (obj is Vector3D otherVector)
            {
                return this == otherVector;
            }
            return false;
        }
        public override int GetHashCode()
        {
           
            return (X, Y, Z).GetHashCode();
        }
        

        public double Magnitude
        {
            get
            {
                return Math.Sqrt((X * X) + (Y * Y) + (Z * Z));
            }
        }

        public override string ToString()
        {
            return $"({X:F2}, {Y:F2}, {Z:F2})";
        }
    }

    public class Program3D
    {
        public static void Main()
        {
            Vector3D a = new Vector3D(1, 2, 3);
            Vector3D b = new Vector3D(4, 5, 6);

            Console.WriteLine(a + b);                             // Output: (5.00, 7.00, 9.00) 
            Console.WriteLine(a - b);                             // Output: (-3.00, -3.00, -3.00) 
            Console.WriteLine(a * 2.0);                           // Output: (2.00, 4.00, 6.00) 
            Console.WriteLine(2.0 * a);                           // Output: (2.00, 4.00, 6.00) 
            Console.WriteLine(a * b);                             // Output: 32 
            Console.WriteLine(-a);                                // Output: (-1.00, -2.00, -3.00) 
            Console.WriteLine(a == new Vector3D(1, 2, 3));       // Output: True 
            Console.WriteLine(a.Magnitude.ToString("F2"));        // Output: 3.74 
        }
    }
}