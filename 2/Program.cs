using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
//Об’єднати два словники, додаючи значення для спільних ключів.
//d1 = {'a': 100, 'b': 200, 'c':300} d2 = {'a': 300, 'b': 200, 'd':400}.
//Вихідний результат:{'a': 400, 'b': 400, 'd': 400, 'c': 300}

class Program
{
    static void Main()
    {
        Dictionary<string, int> d1 = new Dictionary<string, int>
        {
            { "a", 100 },
            { "b", 200 },
            { "c", 300 }
        };

        Dictionary<string, int> d2 = new Dictionary<string, int>
        {
            { "a", 300 },
            { "b", 200 },
            { "d", 400 }
        };

        
        Console.WriteLine("  Словник d1  ");
        foreach (var item in d1)
            Console.WriteLine($"  {item.Key}: {item.Value}");

        Console.WriteLine("\n  Словник d2  ");
        foreach (var item in d2)
            Console.WriteLine($"  {item.Key}: {item.Value}");

        // Створюємо новий словник для результату 
        Dictionary<string, int> result = new Dictionary<string, int>();

        // Копіюємо всі елементи з d1 
        foreach (var item in d1)
        {
            result[item.Key] = item.Value;
        }

        // Проходимо по d2 і об'єднуємо 
        foreach (var item in d2)
        {
            if (result.ContainsKey(item.Key))
                result[item.Key] = result[item.Key] + item.Value;
            else
                result[item.Key] = item.Value;
        }

        //  Виводимо результат 
        Console.WriteLine("\n  Результат після об'єднання  ");
        foreach (var item in result)
            Console.WriteLine($"  {item.Key}: {item.Value}");

        //Зберігаємо у JSON
        string json = JsonSerializer.Serialize(result,
            new JsonSerializerOptions { WriteIndented = true });

        string jsonPath = @"C:\Users\Admin\RiderProjects\practice1pr\2\NewFile2.txt"; // 👈 змін на свій шлях
        File.WriteAllText(jsonPath, json);

        Console.WriteLine("\n  JSON  ");
        Console.WriteLine(json);
        Console.WriteLine($"\nЗбережено у: {jsonPath}");
    }
}