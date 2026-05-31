using System;
using System.IO;

namespace KR1;

public class Worker
{
    public void Run()
    {
        Zadacha1(); // Вызов методов первого блока
        Console.WriteLine("Блок 2:");
        Console.ReadLine(); // Ожидание нажатия Enter, чтобы успеть сделать скриншот

        Zadacha2(); // Вызов методов второго блока
        Console.WriteLine("Блок 3:");
        Console.ReadLine(); // Ожидание нажатия Enter для следующего скрина

        Zadacha3(); // Вызов методов третьего блока
        Console.WriteLine("завершено");

        Console.ReadLine(); // Остановка программы, чтобы консоль не закрылась
    }

    void Zadacha1()
    {
        Console.WriteLine("Блок 1а: Декомпозиция - сборка ПК"); // Вывод названия блока
        KupitDetali(); // Вызов первого этапа (декомпозиция задачи на шаги)
        VstavitProtsessor(); // Вызов второго этапа
        ZakrutitKuler(); // Вызов третьего этапа

        Console.WriteLine("Блок 1б: ООП - описание животных");
        Cat domashniy = new Cat(); // Создание объекта класса Cat
        domashniy.Lapy = 4; // Присвоение значения свойству объекта
        domashniy.Imya = "Барсик"; // Установка имени кота
        
        Console.WriteLine("Блок 1в: Статический метод - константы вселенной");
        int skorost = Cosmos.SkorostSveta(); // Вызов статического метода без создания экземпляра класса Cosmos
    }

    // Пустые методы для демонстрации декомпозиции
    void KupitDetali() { }
    void VstavitProtsessor() { }
    void ZakrutitKuler() { }

    void Zadacha2()
    {
        Console.WriteLine("Блок 2а: Простые методы");
        OtdatPrikaz("Активировать щиты"); // Передача строкового аргумента в метод

        Console.WriteLine("Блок 2б: Наследование - классы персонажей в игре");
        Mag gandalf = new Mag(); // Создание объекта дочернего класса
        gandalf.Zdorovie = 100; // Обращение к полю, унаследованному от базового класса Geroi
        gandalf.KastovatFaerbol(); // Вызов собственного метода класса Mag

        Console.WriteLine("Блок 2в: Сохранение прогресса в файл");
        using (FileStream fs = new FileStream("save_game.dat", FileMode.OpenOrCreate)) // Открытие файлового потока с автоматическим закрытием (using)
        {
            byte[] saveData = new byte[] { 255, 0, 128 }; // Создание массива байтов для записи
            fs.Write(saveData, 0, saveData.Length); // Запись массива в файл начиная с нулевого индекса
        }
    }

    void OtdatPrikaz(string komanda)
    {
        Console.WriteLine(komanda); // Вывод переданной команды на экран
    }

    void Zadacha3()
    {
        Console.WriteLine("Блок 3а: Оператор as - проверка неизвестного лута");
        object lyt = "лечебное зелье"; // Объявление переменной базового типа object
        string zelye = lyt as string; // Безопасное приведение типа с помощью оператора as
        if (zelye != null) Console.WriteLine("Используем: " + zelye); // Проверка успешности приведения (на null) перед использованием
        
        Console.WriteLine("Блок 3б: Слияние двух плейлистов в один микс");
        int[] rokTreki = new int[8] { 1, 2, 3, 4, 5, 6, 7, 8 }; // Создание первого массива размерностью 8
        int[] rapTreki = new int[8] { 10, 20, 30, 40, 50, 60, 70, 80 }; // Создание второго массива размерностью 8
        int[] miksPleyList = new int[16]; // Создание итогового массива размерностью 16 (8+8)
        
        int index = 0; // Вспомогательная переменная для отслеживания текущей позиции в новом массиве
        for (int i = 0; i < 8; i++) // Цикл по элементам исходных массивов
        {
            miksPleyList[index] = rokTreki[i]; // Запись элемента из первого массива
            index++; // Сдвиг индекса
            miksPleyList[index] = rapTreki[i]; // Запись элемента из второго массива
            index++; // Сдвиг индекса для следующей итерации
        }

        Console.WriteLine("Блок 3в: Режимы FileAccess - права доступа");
        using FileStream f1 = new FileStream("pravila.txt", FileMode.OpenOrCreate, FileAccess.Read); // Открытие файла только для чтения
        using FileStream f2 = new FileStream("logi_oshibok.txt", FileMode.OpenOrCreate, FileAccess.Write); // Открытие файла только для записи
        using FileStream f3 = new FileStream("config.ini", FileMode.OpenOrCreate, FileAccess.ReadWrite); // Открытие файла для чтения и записи
    }
}

class Cosmos
{
    public static int SkorostSveta() // Статический метод, не требующий создания объекта
    {
        return 299792; 
    }
}

class Animal
{
    public int Lapy; // Поле базового класса
}

class Cat : Animal // Класс Cat наследует класс Animal
{
    public string Imya; // Собственное поле класса-наследника
}

class Geroi
{
    public int Zdorovie; // Поле базового класса
}

class Mag : Geroi // Класс Mag наследует класс Geroi
{
    public void KastovatFaerbol()
    {
        Console.WriteLine("Бум!");
    }
}