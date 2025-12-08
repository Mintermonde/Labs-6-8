using System;

class Program
{
    private Random rnd = new Random();
    int[] RandomArray(int n)
    {
        int[] a = new int[n];
        for (int i = 0; i < n; i++)
        {
            a[i] = rnd.Next(0, 51);
        }
        return a;
    }
    int SumArray(int[] arr)
    {
        int sum = 0;
        for (int i = 0; i < arr.Length; i++)
        {
            sum += arr[i];
        }
        return sum;
    }
    void Main()
    {
        const int n = 10;
        int[] arr1 = RandomArray(n);
        int[] arr2 = RandomArray(n);
        int[] arr3 = RandomArray(n);
        int sum1 = SumArray(arr1);
        int sum2 = SumArray(arr2);
        int sum3 = SumArray(arr3);
        Console.WriteLine("Сумма элементов массива 1: " + sum1);
        Console.WriteLine("Сумма элементов массива 2: " + sum2);
        Console.WriteLine("Сумма элементов массива 3: " + sum3);
    }
}
