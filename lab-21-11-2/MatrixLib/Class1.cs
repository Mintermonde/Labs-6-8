namespace MatrixLib
{
    public class MatrixProcessor
    {
        public int[] GetRowWithGlobalMax(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (rows != 7 || cols != 6)
                throw new ArgumentException("Матрица должна быть размером 7x6");

            int max = matrix[0, 0];
            int maxRow = 0;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] > max)
                    {
                        max = matrix[i, j];
                        maxRow = i;
                    }
                }
            }

            int[] result = new int[cols];
            for (int j = 0; j < cols; j++)
                result[j] = matrix[maxRow, j];

            return result;
        }
    }
}
