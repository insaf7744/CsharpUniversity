namespace CsharpUniversity;

public class Worker
{
    public void Run()
    {
        // Запускаем задачи 1 уровня
        ExecuteTask8();
        Console.WriteLine();
        ExecuteTask9();
        Console.WriteLine();
        ExecuteTask10();
        Console.WriteLine();
        ExecuteTask11();
        Console.WriteLine();
        ExecuteTask12();
        Console.WriteLine();

        // Запускаем задачи 2 уровня
        ExecuteLevel2Task2();
        Console.WriteLine();
        ExecuteLevel2Task5();
        Console.WriteLine();
        ExecuteLevel2Task8();
    }

    private void ExecuteTask8()
    {
        long sum = 0;
        long fact = 1;
        for (int n = 1; n <= 6; n++)
        {
            fact *= n;
            sum += fact;
        }
        Console.WriteLine($"Сумма 1! + 2! + ... + 6! = {sum}");
    }

    private void ExecuteTask9()
    {
        double sum = 0;
        long fact = 1;

        for (int i = 1; i <= 6; i++)
        {
            fact *= i;
            double term = Math.Pow(-1, i) * Math.Pow(5, i) / fact;
            sum += term;
        }
        Console.WriteLine($"Результат S = {sum:F4}");
    }

    private void ExecuteTask10()
    {
        int number = 3;
        int power = 7;
        long result = 1;

        for (int i = 0; i < power; i++)
        {
            result *= number;
        }
        Console.WriteLine($"3 в степени 7 = {result}");
    }

    private void ExecuteTask11()
    {
        Console.Write("а) ");
        for (int i = 1; i <= 6; i++)
        {
            Console.Write($"{i} ");
        }
        Console.WriteLine();

        Console.Write("б) ");
        for (int i = 1; i <= 6; i++)
        {
            Console.Write("5 ");
        }
        Console.WriteLine();
    }

    private void ExecuteTask12()
    {
        Console.Write("Введите x (например, 2): ");
        string? input = Console.ReadLine();
        
        if (double.TryParse(input, out double x) && x != 0)
        {
            double sum = 1.0; 
            double currentPow = 1.0;

            for (int i = 1; i <= 10; i++)
            {
                currentPow *= x; 
                sum += 1.0 / currentPow;
            }
            Console.WriteLine($"При x = {x}, сумма S = {sum:F4}");
        }
        else
        {
            Console.WriteLine("Ошибка: введено некорректное число или ноль.");
        }
    }

    private void ExecuteLevel2Task2()
    {
        Console.WriteLine("Уровень 2, Задача 2");
        int L = 30000;
        int p = 1;
        int n = 1;

        while (true)
        {
            if (p * n > L)
            {
                n -= 3;
                break;
            }
            p *= n;
            n += 3;
        }
        
        Console.WriteLine($"Наибольшее значение n = {n}");
    }

    private void ExecuteLevel2Task5()
    {
        Console.WriteLine("Уровень 2, Задача 5");
        int N = 25; // Пример
        int M = 4;  // Пример
        int quotient = 0;
        int remainder = N;

        while (remainder >= M)
        {
            remainder -= M;
            quotient++;
        }

        Console.WriteLine($"При делении {N} на {M}: частное = {quotient}, остаток = {remainder}");
    }

    private void ExecuteLevel2Task8()
    {
        Console.WriteLine("Уровень 2, Задача 8");
        double amount = 10000;
        double target = amount * 2;
        double rate = 0.08;
        int months = 0;

        while (amount < target)
        {
            amount += amount * rate;
            months++;
        }

        Console.WriteLine($"Сумма удвоится через {months} месяцев.");
    }

    private void ExecuteLevel3Task1()
    {
        Console.WriteLine("Уровень 3, Задача 1");
        double a = 0.1;
        double b = 1;
        double h = 0.1;

        for (double x = a; x <= b + 0.0001; x += h)
        {
            double sum = 0;
            double term = 1; // для i=0
            long fact = 1;
            int sign = 1;
            
            for (int i = 0; ; i++)
            {
                if (i > 0)
                {
                    fact *= (2 * i - 1) * (2 * i);
                    sign *= -1;
                }
                
                term = sign * Math.Pow(x, 2 * i) / fact;
                
                if (Math.Abs(term) < 0.0001)
                    break;
                    
                sum += term;
            }

            double y = Math.Cos(x);
            Console.WriteLine($"x = {x:F1}, s = {sum:F4}, y = {y:F4}");
        }
    }

    private void ExecuteLevel3Task3()
    {
        Console.WriteLine("Уровень 3, Задача 3");
        double a = 0.1;
        double b = 1;
        double h = 0.1;

        for (double x = a; x <= b + 0.0001; x += h)
        {
            double sum = 1;
            long fact = 1;
            
            for (int i = 1; ; i++)
            {
                fact *= i;
                double term = Math.Cos(i * x) / fact;
                
                if (Math.Abs(term) < 0.0001)
                    break;
                    
                sum += term;
            }

            double y = Math.Exp(Math.Cos(x)) * Math.Cos(Math.Sin(x));
            Console.WriteLine($"x = {x:F1}, s = {sum:F4}, y = {y:F4}");
        }
    }

    private void ExecuteLevel3Task4()
    {
        Console.WriteLine("Уровень 3, Задача 4");
        double a = 0.1;
        double b = 1;
        double h = 0.1;

        for (double x = a; x <= b + 0.0001; x += h)
        {
            double sum = 0;
            long fact = 1;
            
            for (int i = 0; ; i++)
            {
                if (i > 0)
                {
                    fact *= i;
                }
                
                double term = (2 * i + 1) * Math.Pow(x, 2 * i) / fact;
                
                if (Math.Abs(term) < 0.0001)
                    break;
                    
                sum += term;
            }

            double y = (1 + 2 * x * x) * Math.Exp(x * x);
            Console.WriteLine($"x = {x:F1}, s = {sum:F4}, y = {y:F4}");
        }
    }
}

