namespace lab2;

public class Worker
{
    public void Run()
    {
        ExecuteTask8();
        
        ExecuteTask9();
        
        
        ExecuteTask10();
        
        
        ExecuteTask1();
        
        
        ExecuteTask2();
       

        ExecuteLevel2Task2();
       
        
        ExecuteLevel2Task3();
        
        
        ExecuteLevel2Task4();
        
        
        ExecuteLevel2Task5();
        
        
        ExecuteLevel2Task9();
        
    }
    
    private void ExecuteTask8()
    {
        Console.WriteLine("Задача 1.8");
        Console.Write("Введите значение x: ");
        if (double.TryParse(Console.ReadLine(), out double x))
        {
            double y;
            if (Math.Abs(x) >= 1)
                y = 0;
            else
                y = x * x - 1;

            Console.WriteLine($"При x = {x}, y = {y}");
        }
        else
        {
            Console.WriteLine("Ошибка: введено некорректное число.");
        }
    }
    
    private void ExecuteTask9()
    {
        Console.WriteLine("Задача 1.9");
        Console.Write("Введите значение x: ");
        if (double.TryParse(Console.ReadLine(), out double x))
        {
            double y;
            if (x <= -1)
                y = 0;
            else if (x > -1 && x <= 0)
                y = 1 + x;
            else
                y = 1;

            Console.WriteLine($"При x = {x}, y = {y}");
        }
        else
        {
            Console.WriteLine("Ошибка: введено некорректное число.");
        }
    }
    
    private void ExecuteTask10()
    {
        Console.WriteLine("Задача 1.10");
        Console.Write("Введите значение x: ");
        if (double.TryParse(Console.ReadLine(), out double x))
        {
            double y;
            if (x <= -1)
                y = 1;
            else if (x > -1 && x <= 1)
                y = -x;
            else
                y = -1;

            Console.WriteLine($"При x = {x}, y = {y}");
        }
        else
        {
            Console.WriteLine("Ошибка: введено некорректное число.");
        }
    }
    
    private void ExecuteTask1()
    {
        Console.WriteLine("Задача 1.1");
        
        double r = 2.0;
        Console.WriteLine($"Проверка для окружности радиусом r = {r}");
        
        Console.Write("Введите координату x: ");
        bool isXValid = double.TryParse(Console.ReadLine(), out double x);
        
        Console.Write("Введите координату y: ");
        bool isYValid = double.TryParse(Console.ReadLine(), out double y);

        if (isXValid && isYValid)
        {
            if (Math.Abs(x * x + y * y - r * r) <= 1e-3) 
            {
                Console.WriteLine($"Точка ({x}, {y}) ЛЕЖИТ на окружности.");
            }
            else
            {
                Console.WriteLine($"Точка ({x}, {y}) НЕ лежит на окружности.");
            }
        }
        else
        {
            Console.WriteLine("Ошибка: введены некорректные координаты.");
        }
    }

    private void ExecuteTask2()
    {
        Console.WriteLine("Задача 1.2");
        
        Console.Write("Введите координату x: ");
        bool isXValid = double.TryParse(Console.ReadLine(), out double x);
        
        Console.Write("Введите координату y: ");
        bool isYValid = double.TryParse(Console.ReadLine(), out double y);

        if (isXValid && isYValid)
        {
            if (y >= 0 && y + Math.Abs(x) <= 1)
            {
                Console.WriteLine($"Точка ({x}, {y}) лежит ВНУТРИ треугольника (или на его границе).");
            }
            else
            {
                Console.WriteLine($"Точка ({x}, {y}) лежит ВНЕ треугольника.");
            }
        }
        else
        {
            Console.WriteLine("Ошибка: введены некорректные координаты.");
        }
    }

    private void ExecuteLevel2Task2()
    {
        Console.WriteLine("Задача 2.2");
        Console.Write("Введите количество точек n: ");
        if (int.TryParse(Console.ReadLine(), out int n) && n > 0)
        {
            Console.Write("Введите радиус круга r: ");
            double.TryParse(Console.ReadLine(), out double r);
            
            Console.Write("Введите координату центра a: ");
            double.TryParse(Console.ReadLine(), out double a);
            
            Console.Write("Введите координату центра b: ");
            double.TryParse(Console.ReadLine(), out double b);

            int count = 0;
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Введите x для точки {i + 1}: ");
                double.TryParse(Console.ReadLine(), out double x);
                
                Console.Write($"Введите y для точки {i + 1}: ");
                double.TryParse(Console.ReadLine(), out double y);

                if ((x - a) * (x - a) + (y - b) * (y - b) <= r * r)
                {
                    count++;
                }
            }
            Console.WriteLine($"Количество точек, попавших в круг: {count}");
        }
        else
        {
            Console.WriteLine("Ошибка: введено некорректное число точек.");
        }
    }
    
    private void ExecuteLevel2Task3()
    {
        Console.WriteLine("Задача 2.3");
        Console.Write("Введите количество учеников n: ");
        if (int.TryParse(Console.ReadLine(), out int n) && n > 0)
        {
            int milkMl = 0;
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Введите вес ученика {i + 1} (в кг): ");
                if (double.TryParse(Console.ReadLine(), out double weight))
                {
                    if (weight < 30)
                    {
                        milkMl += 200;
                    }
                }
            }
            Console.WriteLine($"Ежедневно потребуется {milkMl / 1000.0} литров молока.");
        }
        else
        {
            Console.WriteLine("Ошибка: введено некорректное число учеников.");
        }
    }
    
    private void ExecuteLevel2Task4()
    {
        Console.WriteLine("Задача 2.4");
        Console.Write("Введите количество точек n: ");
        if (int.TryParse(Console.ReadLine(), out int n) && n > 0)
        {
            Console.Write("Введите внутренний радиус r1: ");
            double.TryParse(Console.ReadLine(), out double r1);
            
            Console.Write("Введите внешний радиус r2: ");
            double.TryParse(Console.ReadLine(), out double r2);

            int count = 0;
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Введите x для точки {i + 1}: ");
                double.TryParse(Console.ReadLine(), out double x);
                
                Console.Write($"Введите y для точки {i + 1}: ");
                double.TryParse(Console.ReadLine(), out double y);

                double distSq = x * x + y * y;
                if (distSq >= r1 * r1 && distSq <= r2 * r2)
                {
                    count++;
                }
            }
            Console.WriteLine($"Количество точек, попавших в кольцо: {count}");
        }
        else
        {
            Console.WriteLine("Ошибка: введено некорректное число точек.");
        }
    }
    
    private void ExecuteLevel2Task5()
    {
        Console.WriteLine("Задача 2.5");
        Console.Write("Введите норматив (время): ");
        if (double.TryParse(Console.ReadLine(), out double norm))
        {
            int count = 0;
            for (int i = 0; i < 30; i++)
            {
                Console.Write($"Введите результат спортсмена {i + 1}: ");
                if (double.TryParse(Console.ReadLine(), out double result))
                {
                    if (result <= norm)
                    {
                        count++;
                    }
                }
            }
            Console.WriteLine($"Количество спортсменов, выполнивших норматив: {count}");
        }
        else
        {
            Console.WriteLine("Ошибка: введен некорректный норматив.");
        }
    }

    private void ExecuteLevel2Task9()
    {
        Console.WriteLine("Задача 2.9");
        Console.Write("Введите количество спортсменов n: ");
        if (int.TryParse(Console.ReadLine(), out int n) && n > 0)
        {
            double bestResult = double.MaxValue;
            bool hasValidData = false;
            
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Введите результат спортсмена {i + 1}: ");
                if (double.TryParse(Console.ReadLine(), out double result))
                {
                    if (result < bestResult)
                    {
                        bestResult = result;
                    }
                    hasValidData = true;
                }
            }
            
            if (hasValidData)
            {
                Console.WriteLine($"Лучший результат: {bestResult}");
            }
            else
            {
                Console.WriteLine("Нет корректных результатов.");
            }
        }
        else
        {
            Console.WriteLine("Ошибка: введено некорректное число спортсменов.");
        }
    }
}

