using System;
class Matrices
{
    private int[,] a = new int[3, 3];
    private int[,] b = new int[3, 3];
    private int[,] c = new int[3, 3];

    public Matrices()
    {
      
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                a[i, j] = 0;
                b[i, j] = 0;
                c[i, j] = 0;
            }
        }
    }

    public void InputMatrices()
    {
        Console.WriteLine("\nEnter values for Matrix A: ");
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                Console.Write($"Enter value for A[{i},{j}]: ");
                a[i, j] = Convert.ToInt32(Console.ReadLine());
            }
        }

        Console.WriteLine("\nEnter values for Matrix B: ");
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                Console.Write($"Enter value for B[{i},{j}]: ");
                b[i, j] = Convert.ToInt32(Console.ReadLine());
            }
        }
    }

    // Method to display a matrix
    private void DisplayMatrix(int[,] matrix, string name)
    {
        Console.WriteLine($"\nMatrix {name}:");
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                Console.Write(matrix[i, j] + "\t");
            }
            Console.WriteLine();
        }
    }

    // iv. Method to add matrices a and b
    public void AddMatrices()
    {
        Console.WriteLine("\n addition ");

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                c[i, j] = a[i, j] + b[i, j];
            }
        }

        DisplayMatrix(c, "C (A + B)");
    }

    // v. Method to subtract 
    public void SubtractMatrices()
    {
        Console.WriteLine("\n subtraction of matrix");

       
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                c[i, j] = b[i, j] - a[i, j];
            }
        }
        DisplayMatrix(c, "C (B - A)");
    }

    // vi. Method to multiply 
    public void MultiplyMatrices()
    {
        Console.WriteLine("\n multiplication");

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                c[i, j] = 0; 
                for (int k = 0; k < 3; k++)
                {
                    c[i, j] = c[i, j] + (a[i, k] * b[k, j]);
                }
            }
        }

        DisplayMatrix(c, "C (A × B)");
    }
    public void DisplayOriginalMatrices()
    {
        DisplayMatrix(a, "A");
        DisplayMatrix(b, "B");
    }
}
class Program
{
    static void Main(string[] args)
    {
        Matrices matrices = new Matrices();

        matrices.InputMatrices();

        matrices.DisplayOriginalMatrices();

        matrices.AddMatrices();

        Console.ReadLine();
    }
}