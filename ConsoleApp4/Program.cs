using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ////Задание 1
            //int[] numbers = new int[10];
            //Random random = new Random();

            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    numbers[i] = random.Next(0, 100);
            //}

            //int sum = 0;
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    sum += numbers[i];
            //}

            //double average = (double)sum / numbers.Length;

            //int evenCount = 0;
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    if (numbers[i] % 2 == 0)
            //    {
            //        evenCount++;
            //    }
            //}

            //Console.WriteLine($"Массив: {string.Join(", ", numbers)}");
            //Console.WriteLine($"Сумма всех элементов: {sum}");
            //Console.WriteLine($"Среднее арифметическое: {average:F2}");
            //Console.WriteLine($"Количество четных чисел: {evenCount}");














            //    //Задание 2
            //    string[] strings = {
            //    "play",
            //    "banana",
            //    "tatatata",
            //    "dodododo",
            //    "programming",
            //    "pamparampampam",
            //    "yeeeeeees"
            //};

            //    Console.WriteLine("Массив строк:");
            //    for (int i = 0; i < strings.Length; i++)
            //    {
            //        Console.WriteLine($"[{i}] {strings[i]}");
            //    }

            //    string longestString = strings[0];
            //    foreach (string str in strings)
            //    {
            //        if (str.Length > longestString.Length)
            //        {
            //            longestString = str;
            //        }
            //    }
            //    Console.WriteLine($"Самая длинная строка: \"{longestString}\" (длина: {longestString.Length} символов)");

            //    Console.Write("Введите подстроку для поиска: ");
            //    string substring = Console.ReadLine();

            //    Console.WriteLine($"\nСтроки, содержащие \"{substring}\":");
            //    bool foundAny = false;
            //    for (int i = 0; i < strings.Length; i++)
            //    {
            //        if (strings[i].Contains(substring))
            //        {
            //            Console.WriteLine($"[{i}] {strings[i]}");
            //            foundAny = true;
            //        }
            //    }
            //    if (!foundAny)
            //    {
            //        Console.WriteLine("Строк с такой подстрокой не найдено.");
            //    }


            //    Console.Write("Введите строку для поиска индекса: ");
            //    string searchString = Console.ReadLine();

            //    int firstIndex = -1;
            //    for (int i = 0; i < strings.Length; i++)
            //    {
            //        if (string.Equals(strings[i], searchString, StringComparison.OrdinalIgnoreCase))
            //        {
            //            firstIndex = i;
            //            break;
            //        }
            //    }

            //    if (firstIndex != -1)
            //    {
            //        Console.WriteLine($"Первое вхождение строки \"{searchString}\" найдено по индексу: {firstIndex}");
            //    }
            //    else
            //    {
            //        Console.WriteLine($"Строка \"{searchString}\" не найдена в массиве.");
            //    }













            ////Задание 3
            //double[] numbers = { 3.19, 2.89, 1.58, 8.69, 8.28, 7.67, 8.51, 5.47, 7.29, 0.57, 2.35, 8.13, 6.67, 4.20, 3.44, 6.78 };

            //Console.WriteLine("Массив вещественных чисел:");
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    Console.WriteLine($"[{i}] {numbers[i]:F2}");
            //}
            //Console.WriteLine();

            //double min = numbers[0];
            //double max = numbers[0];

            //foreach (double number in numbers)
            //{
            //    if (number < min) min = number;
            //    if (number > max) max = number;
            //}

            //Console.WriteLine($"Минимальный элемент: {min:F2}");
            //Console.WriteLine($"Максимальный элемент: {max:F2}");

            //double difference = max - min;
            //Console.WriteLine($"Разность между максимальным и минимальным: {difference:F2}");

            //double sum = 0;
            //foreach (double number in numbers)
            //{
            //    sum += number;
            //}
            //double average = sum / numbers.Length;
            //Console.WriteLine($"Среднее арифметическое: {average:F2}");

            //Console.WriteLine("\nЭлементы, которые больше среднего арифметического:");
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    if (numbers[i] > average)
            //    {
            //        Console.WriteLine($"[{i}] {numbers[i]:F2}");
            //    }
            //}


















            ////Задание 4
            //int[] numbers = new int[10];
            //Random random = new Random();


            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    numbers[i] = random.Next(0, 10);
            //}
            //Console.WriteLine("Исходный массив: " + string.Join(", ", numbers));

            //int nonZeroCount = 0;
            //foreach (int number in numbers)
            //{
            //    if (number != 0)
            //    {
            //        nonZeroCount++;
            //    }
            //}

            //int[] result = new int[nonZeroCount];
            //int index = 0;

            //foreach (int number in numbers)
            //{
            //    if (number != 0)
            //    {
            //        result[index] = number;
            //        index++;
            //    }
            //}

            //Console.WriteLine("Массив без нулей: " + string.Join(", ", result));
            //Console.WriteLine($"Размер исходного массива: {numbers.Length}");
            //Console.WriteLine($"Размер нового массива: {result.Length}");
















            ////Задание 5
            //// Два параллельных массива: ФИО и Должности
            //string[] fullNames = {
            //            "Закирова Ралина Раисовна",
            //            "Мизенков Даниил Русланович",
            //            "Афаанасьева Лина Дмитриевна",
            //            "Садриев Амир Анфисович",
            //            "Кабанов Иван Дмитриевич",
            //            "Тарасова Ксения Александровна",
            //            "Лебедева Анна СЕргеевна",
            //            "Мунахметова Адиля Рустемовна"
            //        };

            //string[] positions = {
            //            "Повар",
            //            "Строитель",
            //            "Няня",
            //            "дотер",
            //            "Дизайнер",
            //            "учитель",
            //            "экстрасенс",
            //            "мама"
            //        };

            //Console.WriteLine("Все сотрудники:");
            //for (int i = 0; i < fullNames.Length; i++)
            //{
            //    Console.WriteLine($"{i + 1}. {fullNames[i]} - {positions[i]}");
            //}
            //Console.WriteLine();

            //Console.Write("Введите должность: ");
            //string position = Console.ReadLine();

            //Console.WriteLine($"\nСотрудники на должности '{position}':");
            //bool found = false;
            //for (int i = 0; i < positions.Length; i++)
            //{
            //    if (positions[i].Contains(position))
            //    {
            //        Console.WriteLine($"- {fullNames[i]}");
            //        found = true;
            //    }
            //}
            //if (!found) Console.WriteLine("Не найдено.");

            //Console.Write("\nВведите первую букву фамилии: ");
            //string letter = Console.ReadLine().ToUpper();

            //Console.WriteLine($"\nСотрудники с фамилией на '{letter}':");
            //found = false;
            //for (int i = 0; i < fullNames.Length; i++)
            //{
            //    if (fullNames[i].StartsWith(letter, StringComparison.OrdinalIgnoreCase))
            //    {
            //        Console.WriteLine($"- {fullNames[i]} - {positions[i]}");
            //        found = true;
            //    }
            //}
            //if (!found) Console.WriteLine("Не найдено.");


            //Console.WriteLine("\nВсе сотрудники (отсортированные):");
            //var sortedIndices = Enumerable.Range(0, fullNames.Length)
            //    .OrderBy(i => fullNames[i])
            //    .ToArray();

            //foreach (int i in sortedIndices)
            //{
            //    Console.WriteLine($"- {fullNames[i]} - {positions[i]}");
            //}














            //    //Задание 6
            //    double[] temperatures = {
            //                15.5, 17.2, 14.8, 16.3, 18.1, 20.5, 22.3,
            //                19.8, 17.6, 16.9, 15.2, 14.1, 13.5, 12.8,
            //                11.2, 10.5, 9.8, 12.3, 15.7, 18.9, 21.2,
            //                23.5, 25.1, 24.8, 22.6, 20.3, 18.7, 16.4,
            //                14.9, 13.2
            //            };

            //    Console.WriteLine("Температуры за месяц:");
            //    PrintTemperatures(temperatures);
            //    Console.WriteLine();

            //    // 1. Самая теплая и холодная неделя
            //    FindWarmestAndColdestWeeks(temperatures);

            //    // 2. Дни с температурой выше средней
            //    FindDaysAboveAverage(temperatures);

            //    // 3. Группировка по диапазонам
            //    GroupTemperaturesByRange(temperatures);
            //}

            //static void PrintTemperatures(double[] temps)
            //{
            //    for (int i = 0; i < temps.Length; i++)
            //    {
            //        Console.WriteLine($"День {i + 1,2}: {temps[i],4}°C");
            //    }
            //}

            //static void FindWarmestAndColdestWeeks(double[] temps)
            //{
            //    int daysInWeek = 7;
            //    int weeks = temps.Length / daysInWeek;

            //    var weekAverages = new List<(int week, double avgTemp)>();

            //    for (int week = 0; week < weeks; week++)
            //    {
            //        double sum = 0;
            //        for (int day = 0; day < daysInWeek; day++)
            //        {
            //            int index = week * daysInWeek + day;
            //            sum += temps[index];
            //        }
            //        double avg = sum / daysInWeek;
            //        weekAverages.Add((week + 1, avg));
            //    }

            //    var warmestWeek = weekAverages.OrderByDescending(w => w.avgTemp).First();
            //    var coldestWeek = weekAverages.OrderBy(w => w.avgTemp).First();

            //    Console.WriteLine("Анализ по неделям:");
            //    Console.WriteLine($"Самая теплая неделя: {warmestWeek.week} (средняя: {warmestWeek.avgTemp:F1}°C)");
            //    Console.WriteLine($"Самая холодная неделя: {coldestWeek.week} (средняя: {coldestWeek.avgTemp:F1}°C)");
            //    Console.WriteLine();
            //}

            //static void FindDaysAboveAverage(double[] temps)
            //{
            //    double average = temps.Average();
            //    var aboveAverage = new List<(int day, double temp)>();

            //    for (int i = 0; i < temps.Length; i++)
            //    {
            //        if (temps[i] > average)
            //        {
            //            aboveAverage.Add((i + 1, temps[i]));
            //        }
            //    }

            //    Console.WriteLine($"Средняя температура за месяц: {average:F1}°C");
            //    Console.WriteLine($"Дни с температурой выше средней ({aboveAverage.Count} дней):");

            //    foreach (var day in aboveAverage)
            //    {
            //        Console.WriteLine($"День {day.day,2}: {day.temp,4}°C");
            //    }
            //    Console.WriteLine();
            //}

            //static void GroupTemperaturesByRange(double[] temps)
            //{
            //    var ranges = new Dictionary<string, (double min, double max)>
            //    {
            //        ["Мороз"] = (-50, 0),
            //        ["Холодно"] = (0, 10),
            //        ["Прохладно"] = (10, 15),
            //        ["Тепло"] = (15, 20),
            //        ["Жарко"] = (20, 50)
            //    };

            //    var grouped = new Dictionary<string, List<(int day, double temp)>>();

            //    // Инициализируем группы
            //    foreach (var range in ranges.Keys)
            //    {
            //        grouped[range] = new List<(int day, double temp)>();
            //    }

            //    // Группируем температуры
            //    for (int i = 0; i < temps.Length; i++)
            //    {
            //        foreach (var range in ranges)
            //        {
            //            if (temps[i] > range.Value.min && temps[i] <= range.Value.max)
            //            {
            //                grouped[range.Key].Add((i + 1, temps[i]));
            //                break;
            //            }
            //        }
            //    }

            //    Console.WriteLine("Группировка температур по диапазонам:");
            //    foreach (var group in grouped.OrderBy(g => ranges[g.Key].min))
            //    {
            //        Console.WriteLine($"{group.Key,-10}: {group.Value.Count,2} дней");
            //        if (group.Value.Any())
            //        {
            //            var days = string.Join(", ", group.Value.Select(d => $"день {d.day}({d.temp:F1}°)"));
            //            Console.WriteLine($"           {days}");
            //        }
            //    }














            ////Задание 7
            //string[] productsData = {
            //         "лэптоп-12000000-Электроника",
            //        "мобильный-5000-Электроника",
            //        "футболка-1500-Одежда",
            //        "джинсы-3000-Одежда",
            //        "кофеаппарат-8000-Бытовая техника",
            //        "СВЧ-печь-12000-Бытовая техника",
            //        "издание-500-Книги",
            //        "наушники-4500-Электроника",
            //        "спортивная обувь-4000-Обувь",
            //        "таблет-55000-Электроника",
            //        "холодильный аппарат-45000-Бытовая техника",
            //        "блузка-2000-Одежда"
            //        };
            ////Console.WriteLine("Исходный массив: " + string.Join(",", productsData));

            //Console.WriteLine("Введите фильтр по категории");
            //string filter = Console.ReadLine();

            //var filtered = productsData.Where(b => Convert.ToString(b.Split('-')[2]) == filter);

            //if (filtered.Count() > 0) { Console.WriteLine($"Продукты с фильтром по категории: {filter}"); }
            //else { Console.WriteLine($"Продукты с фильтром {filter} не найдены"); }
            //foreach (var product in filtered)
            //{ Console.WriteLine($" {product.Split('-')[0]}"); }

            //Console.WriteLine("Введите фильтр минимальной цены");
            //int minCost = Convert.ToInt32(Console.ReadLine());

            //Console.WriteLine("Введите фильтр максимальной цены");
            //int maxCost = Convert.ToInt32(Console.ReadLine());

            //var filteredminCost = productsData.Where(b => Convert.ToInt32(b.Split('-')[1]) >= minCost);
            //var filteredCost = filteredminCost.Where(b => Convert.ToInt32(b.Split('-')[1]) <= maxCost);
            //var filteredOrderCost = filteredCost.OrderByDescending(b => Convert.ToInt32(b.Split('-')[1]));
            //if (filteredCost.Count() > 0) { Console.WriteLine($"Продукты с фильтром по убыванию цены:"); }
            //else { Console.WriteLine($"Продукты с фильтром по цене не найдены"); }
            //foreach (var product in filteredOrderCost)
            //{
            //    Console.WriteLine($" {product.Split('-')[0]}");
            //}



















            ////Задание 8
            //            double[] results = { 85, 92, 78, 96, 67, 88, 74, 91, 83, 79, 95, 82, 76, 89, 72, 98, 81, 87, 93, 68 };

            //var sorted = results.OrderBy(x => x).ToArray();

            //double median;
            //if (sorted.Length % 2 == 0)
            //{ // Четное
            //    int middleIndex1 = sorted.Length / 2 - 1;
            //    int middleIndex2 = sorted.Length / 2;
            //    double middleValue1 = sorted[middleIndex1];
            //    double middleValue2 = sorted[middleIndex2];
            //    median = (middleValue1 + middleValue2) / 2.0;
            //}
            //else
            //{// Нечетное
            //    int middleIndex = sorted.Length / 2;
            //    median = sorted[middleIndex];
            //}

            //// Стандартное отклонение
            //double mean = sorted.Average();
            //double stdDev = Math.Sqrt(sorted.Average(x => Math.Pow(x - mean, 2)));

            //// Топ-10%
            //var top10 = sorted.Skip((int)(sorted.Length * 0.9)).ToArray();

            //var grp = new List<string>();

            //// Группируем элементы отсортированного массива
            //foreach (var group in sorted.GroupBy(x => (int)(x / 10) * 10))
            //{
            //    int rangeStart = group.Key;
            //    int rangeEnd = group.Key + 9;

            //    int countInGroup = group.Count();

            //    double percentage = (double)countInGroup / sorted.Length * 100;
            //    string resultString = $"{rangeStart}-{rangeEnd}: {countInGroup} ({percentage:F1}%)";
            //    grp.Add(resultString);
            //}

            //Console.WriteLine($"Медиана: {median:F1}");
            //Console.WriteLine($"Стандартное отклонение: {stdDev:F1}");
            //Console.WriteLine($"Топ 10% лучших результатов: {string.Join(" ", top10.Select(x => x.ToString("F0")))}");
            //Console.WriteLine($"Группировка по интервалам:\n{string.Join("\n", grp)}");





















            ////Задание 9 
            //string[] studentsData = {
            //        "Лина-5-5-5-5-5",
            //        "Ралина-5-5-5-5-5",
            //        "Амир-5-5-5-5-5",
            //        "Алена-2-3-2-3-2",
            //        "Виталик-4-4-5-4-4",
            //        "Миша-5-4-5-5-4"
            //    };

            ////Поиск студентов со средним баллом выше заданного
            //double minAverage = 4.0;
            //Console.WriteLine($"Студенты со средним баллом выше {minAverage}:");
            //foreach (var student in studentsData)
            //{
            //    var parts = student.Split('-');
            //    var grades = parts.Skip(1).Select(int.Parse);
            //    double average = grades.Average();

            //    if (average > minAverage)
            //        Console.WriteLine($"{parts[0]}: {average:F2}");
            //}

            //// Рейтинг студентов по успеваемости
            //Console.WriteLine("\nРейтинг студентов:");
            //var rankedStudents = studentsData
            //    .Select(s =>
            //    {
            //        var parts = s.Split('-');
            //        return new
            //        {
            //            Name = parts[0],
            //            Average = parts.Skip(1).Select(int.Parse).Average()
            //        };
            //    })
            //    .OrderByDescending(s => s.Average);

            //int rank = 1;
            //foreach (var student in rankedStudents)
            //    Console.WriteLine($"{rank++}. {student.Name}: {student.Average:F2}");

            //// Автоматическое определение отличников и двоечников
            //Console.WriteLine("\nОтличники (средний балл > 4.5):");
            //foreach (var student in studentsData)
            //{
            //    var parts = student.Split('-');
            //    var average = parts.Skip(1).Select(int.Parse).Average();
            //    if (average >= 4.5)
            //        Console.WriteLine($"{parts[0]}: {average:F2}");
            //}

            //Console.WriteLine("\nДвоечники (средний балл < 3.0):");
            //foreach (var student in studentsData)
            //{
            //    var parts = student.Split('-');
            //    var average = parts.Skip(1).Select(int.Parse).Average();
            //    if (average < 3.0)
            //        Console.WriteLine($"{parts[0]}: {average:F2}");
            //}

            //// Статистика по всем оценкам
            //Console.WriteLine("\nОбщая статистика:");
            //var allGrades = studentsData
            //    .SelectMany(s => s.Split('-').Skip(1).Select(int.Parse));

            //Console.WriteLine($"Средний балл по всем студентам: {allGrades.Average():F2}");
            //Console.WriteLine($"Максимальный балл: {allGrades.Max()}");
            //Console.WriteLine($"Минимальный балл: {allGrades.Min()}");
        }
    }
}
