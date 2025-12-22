using MatrixLib;

const int rows = 7;
const int cols = 6;

int[,] matrix = new int[rows, cols];

Console.WriteLine("Введите элементы целочисленной матрицы 7x6 по строкам:");

for (int i = 0; i < rows; i++)
{
    Console.WriteLine($"Строка {i + 1} (6 целых чисел через пробел):");
    string? line = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(line))
    {
        i--;
        continue;
    }

    string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    if (parts.Length != cols)
    {
        Console.WriteLine("Нужно ввести ровно 6 чисел. Повторите строку.");
        i--;
        continue;
    }

    for (int j = 0; j < cols; j++)
        matrix[i, j] = int.Parse(parts[j]);
}

MatrixProcessor processor = new MatrixProcessor();
int[] vector = processor.GetRowWithGlobalMax(matrix);

Console.WriteLine("\nСтрока (вектор), содержащая максимальный элемент матрицы:");
Console.WriteLine(string.Join(" ", vector));