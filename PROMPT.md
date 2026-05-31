# Промпт для ИИ-ассистента (Visual Studio на Windows)

## Контекст

Проект `CsharpUniversity` — лабораторные работы по ООП на C# (.NET 10, Windows Forms).
Студент: Замалов Инсаф Ильшатович, группа БИВТ-25-13.

## Текущая структура

```
CsharpUniversity/
├── lab3/   Console net10.0       — Одномерные массивы
├── lab4/   Console net10.0       — Двумерные массивы (матрицы)
├── lab5/   WinForms net10.0-windows — Наследование и полиморфизм (фигуры)
├── lab6/   WinForms net10.0-windows — Делегаты и события (менеджер задач)
├── lab7/   WinForms net10.0-windows — Крестики-нолики (3×3 и 10×10)
├── lab8/   WinForms net10.0-windows — HTTP + XML + SQLite (RSS лента)
├── lab9/   WinForms net10.0-windows — UDP multicast (доска объявлений)
├── lab10/  WinForms net10.0-windows — TPL Parallel.For (палиндромы)
├── lab11/  WinForms net10.0-windows — REST API (restful-booker)
└── tasks/  PDF-файлы методичек
```

Все csproj: `<TargetFramework>net10.0-windows</TargetFramework>`, `<Nullable>disable</Nullable>`, `<UseWindowsForms>true</UseWindowsForms>`.

## Что нужно от ИИ-ассистента

> Я открыл проект `CsharpUniversity.sln` в Visual Studio 2022 на Windows. Мне нужно, чтобы каждая лабораторная работа (lab3–lab11):
>
> 1. **Собиралась без ошибок** через F6 (Build → Build Solution)
> 2. **Запускалась через F5** (lab3, lab4 — консольное окно; lab5–lab11 — окно Windows Forms)
> 3. **Полностью соответствовала методичке** из папки `tasks/` (ЛР5–ЛР11)
> 4. **Имела студенческий стиль кода** — без излишних комментариев типа `// Паттерн издатель-подписчик`, без чрезмерной абстракции. Минимум комментариев, и только там, где они реально что-то поясняют.
>
> Если что-то не работает — посмотри методичку соответствующей лабы в `tasks/`, исправь код. Если код есть, но не соответствует заданию — допиши/перепиши.
>
> PDF-отчёты в папках `labN/` (имя `Лабораторная Работа N Замалов Инсаф.pdf`) **трогать не нужно** — они уже сгенерированы.
>
> Стиль кода — как в примерах рабочих лаб от друга:
> - `Nullable disable`, без `null!` и без `object?`
> - `private System.ComponentModel.IContainer components = null;`
> - `Form1.Designer.cs` со стандартным VS-комментариями `// labelName` и `this.X.Property = ...`
> - Логику можно выносить в отдельные классы (например `GameLogic.cs`)

## Соответствие лаб методичкам

| Папка | Методичка | Тема |
|-------|-----------|------|
| lab5 | tasks/ЛР5_Наследование_полиморфизм.pdf | Абстрактный `Shape` + `MySquare/MyCircle/MyTriangle`, рисование на форме, клик → площадь |
| lab6 | tasks/ЛР6_Делегаты_события.pdf | Менеджер задач, multicast-делегат, `TaskManager` с `event TaskChanged` |
| lab7 | tasks/ЛР7_GUI_крестики.pdf | Уровень 1: поле 3×3; Уровень 2: 10×10, 5 в ряд; `Paint`+`MouseClick` |
| lab8 | tasks/ЛР8_SQLite_XML.pdf + tasks/ЛР8_доп_SQLite_XML.pdf | RSS-лента (lenta.ru), `HttpWebRequest`, `XmlDocument`, SQLite |
| lab9 | tasks/ЛР9_Сети_UDP.pdf | UDP multicast 235.5.5.1:8001, формат `AD\|имя\|товар\|цена`, фоновый `Task.Run` |
| lab10 | tasks/ЛР10_TPL_Многопоточность.pdf | **Вариант 8**: числа-палиндромы ≤ 10⁷, чей квадрат тоже палиндром; `Parallel.For` + TLS + `Interlocked.Add`, замеры для {1,2,4,8,12,16} потоков |
| lab11 | tasks/ЛР11_HTTP_REST.pdf | restful-booker, авторизация, `Task.WhenAll`, `ListView` |

## Сборка и запуск на Windows

```
File → Open → Project/Solution → CsharpUniversity.sln
Set Startup Project: правый клик на нужной labN → Set as Startup Project
F5 (Debug) или Ctrl+F5 (без отладки)
```

Если NuGet не подтянулся (lab8 нужен `System.Data.SQLite.Core`):
`Tools → NuGet Package Manager → Restore`.
