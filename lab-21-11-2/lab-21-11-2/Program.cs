using System;

class Program
{
    static double[,] BuildMatrix(int n, int m)
    {
        double[,] a = new double[n, m];

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                int I = i + 1;
                int J = j + 1;

                if (J != I)
                {
                    double x = I - J;
                    double cot = Math.Cos(x) / Math.Sin(x);
                    double num = 9.0 * I - J;
                    double den = Math.Pow(I, 3) - Math.Pow(J, 3);
                    double val = cot + Math.Log(num / den);
                    a[i, j] = val;
                }
                else
                {
                    double val = Math.Pow(Math.Log(I + J), 4) - Math.E;
                    a[i, j] = val;
                }
            }
        }
        return a;
    }
    static double[] MaxAbsByColumns(double[,] a)
    {
        int n = a.GetLength(0);
        int m = a.GetLength(1);
        double[] v = new double[m];
        for (int j = 0; j < m; j++)
        {
            double maxAbs = Math.Abs(a[0, j]);
            for (int i = 1; i < n; i++)
            {
                double cur = Math.Abs(a[i, j]);
                if (cur > maxAbs)
                    maxAbs = cur;
            }
            v[j] = maxAbs;
        }
        return v;
    }
    static double SumEvenIndexElements(double[] v)
    {
        double sum = 0.0;
        for (int i = 0; i < v.Length; i++)
        {
            int idx = i + 1;
            if (idx % 2 == 0)
                sum += v[i];
        }
        return sum;
    }
    static void Main()
    {
        int n = 3, m = 4;

        double[,] a = BuildMatrix(n, m);
        double[] v = MaxAbsByColumns(a);
        double s = SumEvenIndexElements(v);
        Console.WriteLine("Матрица A (3x4):");
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
                Console.Write($"{a[i, j],12:F6}");
            Console.WriteLine();
        }
        Console.WriteLine("\nВектор максимальных модулей столбцов:");
        for (int j = 0; j < m; j++)
            Console.Write($"{v[j],12:F6}");
        Console.WriteLine();
        Console.WriteLine("\nСумма элементов вектора с чётными индексами = " + s.ToString("F6"));
    }
}
