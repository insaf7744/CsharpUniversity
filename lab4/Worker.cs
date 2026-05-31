using System;
using System.Threading;
using System.Threading.Tasks;

namespace lab4;

public class Worker
{
    public void Run()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        ExecuteTask1_8();
        ExecuteTask1_9();
        ExecuteTask1_10();
        ExecuteTask1_11();
        ExecuteTask1_12();
        ExecuteTask2_1();
        ExecuteTask2_2();
        ExecuteTask2_3();
        ExecuteTask3_1();
    }

    private void ExecuteTask1_8()
    {
        Console.WriteLine("\nЗадача 1.8");
        int rows = 4, cols = 6;
        int[,] matrix = new int[rows, cols];
        Random rnd = new Random();

        Console.WriteLine("Исходная матрица:");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                matrix[i, j] = rnd.Next(-10, 11);
                Console.Write($"{matrix[i, j],4}");
            }
            Console.WriteLine();
        }

        double[] averages = new double[rows];

        for (int i = 0; i < rows; i++)
        {
            double sum = 0;
            int count = 0;
            for (int j = 0; j < cols; j++)
            {
                if (matrix[i, j] > 0)
                {
                    sum += matrix[i, j];
                    count++;
                }
            }
            if (count > 0)
            {
                averages[i] = sum / count;
            }
            else
            {
                averages[i] = 0;
            }
        }

        Console.Write("Массив средних значений положительных элементов строк: ");
        for (int i = 0; i < averages.Length; i++)
        {
            Console.Write($"{averages[i]:F2}  ");
        }
        Console.WriteLine();
    }

    private void ExecuteTask1_9()
    {
        Console.WriteLine("\nЗадача 1.9");
        int rows = 5, cols = 7;
        int[,] matrix = new int[rows, cols];
        Random rnd = new Random();

        Console.WriteLine("Исходная матрица:");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                matrix[i, j] = rnd.Next(-10, 11);
                Console.Write($"{matrix[i, j],4}");
            }
            Console.WriteLine();
        }

        for (int i = 0; i < rows; i++)
        {
            int max = matrix[i, 0];
            int maxIndex = 0;

            // Ищем максимум в строке
            for (int j = 1; j < cols; j++)
            {
                if (matrix[i, j] > max)
                {
                    max = matrix[i, j];
                    maxIndex = j;
                }
            }

            // Меняем местами 1-й элемент (с индексом 0) и максимальный
            int temp = matrix[i, 0];
            matrix[i, 0] = matrix[i, maxIndex];
            matrix[i, maxIndex] = temp;
        }

        Console.WriteLine("Матрица после обмена:");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{matrix[i, j],4}");
            }
            Console.WriteLine();
        }
    }

    private void ExecuteTask1_10()
    {
        Console.WriteLine("\nЗадача 1.10");
        int rows = 5, cols = 7;
        int[,] matrix = new int[rows, cols];
        Random rnd = new Random();

        Console.WriteLine("Исходная матрица:");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                matrix[i, j] = rnd.Next(-10, 11);
                Console.Write($"{matrix[i, j],4}");
            }
            Console.WriteLine();
        }

        // Ищем строку с максимальным элементом в 3-м столбце (индекс 2)
        int max = matrix[0, 2];
        int maxRowIndex = 0;

        for (int i = 1; i < rows; i++)
        {
            if (matrix[i, 2] > max)
            {
                max = matrix[i, 2];
                maxRowIndex = i;
            }
        }

        // Меняем найденную строку с 4-й строкой (индекс 3)
        for (int j = 0; j < cols; j++)
        {
            int temp = matrix[maxRowIndex, j];
            matrix[maxRowIndex, j] = matrix[3, j];
            matrix[3, j] = temp;
        }

        Console.WriteLine($"Матрица после обмена (макс в 3 столбце был в строке {maxRowIndex + 1}):");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{matrix[i, j],4}");
            }
            Console.WriteLine();
        }
    }

    private void ExecuteTask1_11()
    {
        Console.WriteLine("\nЗадача 1.11");
        int rows = 5, cols = 7;
        int[,] matrix = new int[rows, cols];
        Random rnd = new Random();

        Console.WriteLine("Исходная матрица:");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                matrix[i, j] = rnd.Next(-10, 11);
                Console.Write($"{matrix[i, j],4}");
            }
            Console.WriteLine();
        }

        // Ищем минимальный в 1-м столбце (индекс 0)
        int min = matrix[0, 0];
        int minRowIndex = 0;

        for (int i = 1; i < rows; i++)
        {
            if (matrix[i, 0] < min)
            {
                min = matrix[i, 0];
                minRowIndex = i;
            }
        }

        // Создаем новую матрицу с меньшим количеством строк
        int[,] newMatrix = new int[rows - 1, cols];
        int newI = 0;

        for (int i = 0; i < rows; i++)
        {
            if (i == minRowIndex) continue; // Пропускаем строку с минимумом

            for (int j = 0; j < cols; j++)
            {
                newMatrix[newI, j] = matrix[i, j];
            }
            newI++;
        }

        Console.WriteLine($"Матрица после удаления строки {minRowIndex + 1}:");
        for (int i = 0; i < rows - 1; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{newMatrix[i, j],4}");
            }
            Console.WriteLine();
        }
    }

    private void ExecuteTask1_12()
    {
        Console.WriteLine("\nЗадача 1.12");
        int rows = 6, cols = 7;
        int[,] matrix = new int[rows, cols];
        Random rnd = new Random();

        Console.WriteLine("Исходная матрица:");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                matrix[i, j] = rnd.Next(-10, 11);
                Console.Write($"{matrix[i, j],4}");
            }
            Console.WriteLine();
        }

        // Ищем глобальный максимум
        int max = matrix[0, 0];
        int maxRow = 0, maxCol = 0;

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                if (matrix[i, j] > max)
                {
                    max = matrix[i, j];
                    maxRow = i;
                    maxCol = j;
                }
            }
        }

        // Формируем новую матрицу (на 1 строку и 1 столбец меньше)
        int[,] newMatrix = new int[rows - 1, cols - 1];
        int newI = 0;

        for (int i = 0; i < rows; i++)
        {
            if (i == maxRow) continue;
            int newJ = 0;
            for (int j = 0; j < cols; j++)
            {
                if (j == maxCol) continue;
                newMatrix[newI, newJ] = matrix[i, j];
                newJ++;
            }
            newI++;
        }

        Console.WriteLine($"Матрица после удаления (макс={max} в строке {maxRow + 1}, столбце {maxCol + 1}):");
        for (int i = 0; i < rows - 1; i++)
        {
            for (int j = 0; j < cols - 1; j++)
            {
                Console.Write($"{newMatrix[i, j],4}");
            }
            Console.WriteLine();
        }
    }

    private void ExecuteTask2_1()
    {
        Console.WriteLine("\nЗадача 2.1");
        int rows = 5, cols = 7;
        int[,] matrix = new int[rows, cols];
        Random rnd = new Random();

        Console.WriteLine("Исходная матрица:");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                matrix[i, j] = rnd.Next(-10, 11);
                Console.Write($"{matrix[i, j],4}");
            }
            Console.WriteLine();
        }

        for (int i = 0; i < rows; i++)
        {
            int max = matrix[i, 0];
            int maxCol = 0;

            for (int j = 1; j < cols; j++)
            {
                if (matrix[i, j] > max)
                {
                    max = matrix[i, j];
                    maxCol = j;
                }
            }

            if (maxCol == 0) // Максимум первый
            {
                matrix[i, 1] *= 2;
            }
            else if (maxCol == cols - 1) // Максимум последний
            {
                matrix[i, cols - 2] *= 2;
            }
            else // Максимум в середине
            {
                if (matrix[i, maxCol - 1] < matrix[i, maxCol + 1])
                {
                    matrix[i, maxCol - 1] *= 2;
                }
                else
                {
                    matrix[i, maxCol + 1] *= 2;
                }
            }
        }

        Console.WriteLine("Матрица после умножения соседей максимумов:");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{matrix[i, j],4}");
            }
            Console.WriteLine();
        }
    }

    private void ExecuteTask2_2()
    {
        Console.WriteLine("\nЗадача 2.2");
        int rows = 7, cols = 5;
        int[,] matrix = new int[rows, cols];
        Random rnd = new Random();

        Console.WriteLine("Исходная матрица:");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                matrix[i, j] = rnd.Next(-10, 11);
                Console.Write($"{matrix[i, j],4}");
            }
            Console.WriteLine();
        }

        for (int j = 0; j < cols; j++)
        {
            int posCount = 0;
            int negCount = 0;
            int max = matrix[0, j];
            int maxRow = 0;

            for (int i = 0; i < rows; i++)
            {
                if (matrix[i, j] > 0) posCount++;
                if (matrix[i, j] < 0) negCount++;

                if (matrix[i, j] > max)
                {
                    max = matrix[i, j];
                    maxRow = i;
                }
            }

            if (posCount > negCount)
            {
                matrix[maxRow, j] = 0;
            }
            else
            {
                matrix[maxRow, j] = maxRow + 1; // номер элемента (от 1)
            }
        }

        Console.WriteLine("Измененная матрица:");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{matrix[i, j],4}");
            }
            Console.WriteLine();
        }
    }

    private void ExecuteTask2_3()
    {
        Console.WriteLine("\nЗадача 2.3");
        int rows = 10, cols = 5;
        int[,] matrix = new int[rows, cols];
        Random rnd = new Random();

        Console.WriteLine("Исходная матрица:");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                matrix[i, j] = rnd.Next(-10, 11);
                Console.Write($"{matrix[i, j],4}");
            }
            Console.WriteLine();
        }

        for (int j = 0; j < cols; j++)
        {
            int max = matrix[0, j];
            int maxRow = 0;

            for (int i = 1; i < rows; i++)
            {
                if (matrix[i, j] > max)
                {
                    max = matrix[i, j];
                    maxRow = i;
                }
            }

            // Если максимум в первой половине столбца (индексы от 0 до 4)
            if (maxRow < rows / 2) 
            {
                int sum = 0;
                for (int i = maxRow + 1; i < rows; i++)
                {
                    sum += matrix[i, j];
                }
                matrix[0, j] = sum;
            }
        }

        Console.WriteLine("Измененная матрица:");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{matrix[i, j],4}");
            }
            Console.WriteLine();
        }
    }

    private void ExecuteTask3_1()
    {
        Console.WriteLine("\nЗадача 3.1");
        int rows = 7, cols = 5;
        int[,] matrix = new int[rows, cols];
        Random rnd = new Random();

        Console.WriteLine("Исходная матрица:");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                matrix[i, j] = rnd.Next(-10, 11);
                Console.Write($"{matrix[i, j],4}");
            }
            Console.WriteLine();
        }

        // Сохраним минимумы каждой строки
        int[] mins = new int[rows];
        for (int i = 0; i < rows; i++)
        {
            int min = matrix[i, 0];
            for (int j = 1; j < cols; j++)
            {
                if (matrix[i, j] < min) min = matrix[i, j];
            }
            mins[i] = min;
        }

        // Сортировка "пузырьком" строк матрицы по убыванию их минимумов
        for (int i = 0; i < rows - 1; i++)
        {
            for (int k = 0; k < rows - 1 - i; k++)
            {
                if (mins[k] < mins[k + 1])
                {
                    // Меняем местами минимумы
                    int tempMin = mins[k];
                    mins[k] = mins[k + 1];
                    mins[k + 1] = tempMin;

                    // Меняем местами строки целиком
                    for (int j = 0; j < cols; j++)
                    {
                        int tempMat = matrix[k, j];
                        matrix[k, j] = matrix[k + 1, j];
                        matrix[k + 1, j] = tempMat;
                    }
                }
            }
        }

        Console.WriteLine("Матрица после сортировки строк (по убыванию минимальных элементов):");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{matrix[i, j],4}");
            }
            Console.WriteLine();
        }
    }
}
