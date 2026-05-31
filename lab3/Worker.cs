using System;
using System.Threading;
using System.Threading.Tasks;

namespace lab3;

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
        ExecuteTask2_2();
        ExecuteTask2_4();
        ExecuteTask2_6();
        ExecuteTask3_1();
    }

    private void ExecuteTask1_8()
    {
        Console.WriteLine("\nЗадача 1.8");
        int n = 6;
        int[] arr = new int[n];
        
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Введите элемент {i + 1}: ");
            int.TryParse(Console.ReadLine(), out arr[i]);
        }

        int count = 0;
        for (int i = 0; i < n; i++)
        {
            if (arr[i] < 0)
            {
                count++;
            }
        }

        Console.WriteLine($"Количество отрицательных элементов: {count}");
    }

    private void ExecuteTask1_9()
    {
        Console.WriteLine("\nЗадача 1.9");
        int n = 8;
        int[] arr = new int[n];
        double sum = 0;

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Введите элемент {i + 1}: ");
            int.TryParse(Console.ReadLine(), out arr[i]);
            sum += arr[i];
        }

        double average = sum / n;
        int count = 0;

        for (int i = 0; i < n; i++)
        {
            if (arr[i] > average)
            {
                count++;
            }
        }

        Console.WriteLine($"Среднее значение: {average}");
        Console.WriteLine($"Элементов больше среднего: {count}");
    }

    private void ExecuteTask1_10()
    {
        Console.WriteLine("\nЗадача 1.10");
        int n = 10;
        int[] arr = new int[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Введите элемент {i + 1}: ");
            int.TryParse(Console.ReadLine(), out arr[i]);
        }

        Console.Write("Введите P: ");
        int.TryParse(Console.ReadLine(), out int p);
        
        Console.Write("Введите Q (Q > P): ");
        int.TryParse(Console.ReadLine(), out int q);

        int count = 0;
        for (int i = 0; i < n; i++)
        {
            if (arr[i] > p && arr[i] < q)
            {
                count++;
            }
        }

        Console.WriteLine($"Элементов между P и Q: {count}");
    }

    private void ExecuteTask1_11()
    {
        Console.WriteLine("\nЗадача 1.11");
        int n = 10;
        int[] arr = new int[n];
        int positiveCount = 0;

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Введите элемент {i + 1}: ");
            int.TryParse(Console.ReadLine(), out arr[i]);
            if (arr[i] > 0)
            {
                positiveCount++;
            }
        }

        // Создаем новый массив нужного размера
        int[] positiveArr = new int[positiveCount];
        int index = 0;

        for (int i = 0; i < n; i++)
        {
            if (arr[i] > 0)
            {
                positiveArr[index] = arr[i];
                index++;
            }
        }

        Console.Write("Массив из положительных элементов: ");
        for (int i = 0; i < positiveArr.Length; i++)
        {
            Console.Write(positiveArr[i] + " ");
        }
        Console.WriteLine();
    }

    private void ExecuteTask1_12()
    {
        Console.WriteLine("\nЗадача 1.12");
        int n = 8;
        int[] arr = new int[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Введите элемент {i + 1}: ");
            int.TryParse(Console.ReadLine(), out arr[i]);
        }

        int lastValue = 0;
        int lastIndex = -1;

        // Идем с конца массива
        for (int i = n - 1; i >= 0; i--)
        {
            if (arr[i] < 0)
            {
                lastValue = arr[i];
                lastIndex = i;
                break; // Нашли последний отрицательный и выходим
            }
        }

        if (lastIndex != -1)
        {
            Console.WriteLine($"Последний отрицательный элемент: {lastValue}");
            Console.WriteLine($"Его номер: {lastIndex + 1}");
        }
        else
        {
            Console.WriteLine("Отрицательных элементов нет.");
        }
    }

    private void ExecuteTask2_2()
    {
        Console.WriteLine("\nЗадача 2.2");
        int n = 8;
        int[] arr = new int[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Введите элемент {i + 1}: ");
            int.TryParse(Console.ReadLine(), out arr[i]);
        }

        int max = arr[0];
        int maxIndex = 0;

        for (int i = 1; i < n; i++)
        {
            if (arr[i] > max)
            {
                max = arr[i];
                maxIndex = i;
            }
        }

        int sum = 0;
        for (int i = 0; i < maxIndex; i++)
        {
            sum += arr[i];
        }

        Console.WriteLine($"Сумма элементов до максимального ({max}): {sum}");
    }

    private void ExecuteTask2_4()
    {
        Console.WriteLine("\nЗадача 2.4");
        int n = 8;
        int[] arr = new int[n];
        double sum = 0;

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Введите элемент {i + 1}: ");
            int.TryParse(Console.ReadLine(), out arr[i]);
            sum += arr[i];
        }

        double average = sum / n;
        int max = arr[0];
        int maxIndex = 0;

        for (int i = 1; i < n; i++)
        {
            if (arr[i] > max)
            {
                max = arr[i];
                maxIndex = i;
            }
        }

        for (int i = maxIndex + 1; i < n; i++)
        {
            arr[i] = (int)Math.Round(average);
        }

        Console.Write("Измененный массив: ");
        for (int i = 0; i < n; i++)
        {
            Console.Write(arr[i] + " ");
        }
        Console.WriteLine();
    }

    private void ExecuteTask2_6()
    {
        Console.WriteLine("\nЗадача 2.6");
        int n = 7;
        int[] arr = new int[n];
        double sum = 0;

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Введите элемент {i + 1}: ");
            int.TryParse(Console.ReadLine(), out arr[i]);
            sum += arr[i];
        }

        Console.Write("Введите P: ");
        int.TryParse(Console.ReadLine(), out int p);

        double average = sum / n;
        int closestIndex = 0;
        double minDiff = Math.Abs(arr[0] - average);

        for (int i = 1; i < n; i++)
        {
            double diff = Math.Abs(arr[i] - average);
            if (diff < minDiff)
            {
                minDiff = diff;
                closestIndex = i;
            }
        }

        // Создаем новый массив на 1 элемент больше
        int[] newArr = new int[n + 1];
        int j = 0;

        for (int i = 0; i < n; i++)
        {
            newArr[j] = arr[i];
            j++;
            if (i == closestIndex)
            {
                newArr[j] = p; // Вставляем P после ближайшего
                j++;
            }
        }

        Console.Write("Массив после вставки: ");
        for (int i = 0; i < newArr.Length; i++)
        {
            Console.Write(newArr[i] + " ");
        }
        Console.WriteLine();
    }

    private void ExecuteTask3_1()
    {
        Console.WriteLine("\nЗадача 3.1");
        int n = 10;
        int[] arr = new int[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Введите элемент {i + 1}: ");
            int.TryParse(Console.ReadLine(), out arr[i]);
        }

        // Временный массив для индексов (размер не больше исходного)
        int[] tempIndices = new int[n]; 
        int max = arr[0];
        int count = 0;

        // Один проход массива
        for (int i = 0; i < n; i++)
        {
            if (arr[i] > max)
            {
                max = arr[i];
                count = 0; // Сбрасываем счетчик, если нашли новый максимум
                tempIndices[count] = i;
                count++;
            }
            else if (arr[i] == max)
            {
                tempIndices[count] = i;
                count++;
            }
        }

        // Формируем итоговый массив нужного размера
        int[] maxIndices = new int[count];
        for (int i = 0; i < count; i++)
        {
            maxIndices[i] = tempIndices[i];
        }

        Console.Write($"Индексы максимальных элементов ({max}): ");
        for (int i = 0; i < maxIndices.Length; i++)
        {
            Console.Write(maxIndices[i] + " ");
        }
        Console.WriteLine();
    }
}
