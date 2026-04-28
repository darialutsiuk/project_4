using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace KPI_Hash_Lab
{
    public class Student
    {
        public string LastName { get; set; }
        public double Score { get; set; }
        public bool IsDeleted { get; set; } = false;

        public Student(string lastName, double score = 0)
        {
            LastName = lastName;
            Score = score;
        }

        public override string ToString() => $"{LastName}: {Score}";
    }

    // --- 1. ВІДКРИТЕ ХЕШУВАННЯ (Ланцюжки) ---
    // Підтримує ДВІ хеш-функції: ділення та множення
    public class OpenHashTable
    {
        private int _size;
        private LinkedList<Student>[] _data;
        private bool _useMultiplication;
        private const double A = 0.6180339887; // золотий перетин

        public OpenHashTable(int n, bool useMultiplication = false)
        {
            _size = n;
            _useMultiplication = useMultiplication;
            _data = new LinkedList<Student>[n];
            for (int i = 0; i < n; i++) _data[i] = new LinkedList<Student>();
        }

        // Хеш-функція 1: метод ділення h(K) = sum(chars) mod M
        // Хеш-функція 2: метод множення h(K) = floor(M * (sum * A mod 1))
        private int GetHash(string key)
        {
            double sum = 0;
            foreach (char c in key) sum += c;
            if (_useMultiplication)
                return (int)(_size * ((Math.Abs(sum) * A) % 1));
            else
                return (int)(Math.Abs(sum)) % _size;
        }

        public void Add(Student student)
        {
            int index = GetHash(student.LastName);
            _data[index].AddLast(student);
        }

        public bool Delete(string lastName)
        {
            int index = GetHash(lastName);
            var node = _data[index].FirstOrDefault(s => s.LastName == lastName);
            if (node != null) { _data[index].Remove(node); return true; }
            return false;
        }

        public int GetSearchSteps(string lastName)
        {
            int index = GetHash(lastName);
            int steps = 0;
            if (_data[index].Count == 0) return 1;
            foreach (var s in _data[index])
            {
                steps++;
                if (s.LastName == lastName) return steps; // вдалий
            }
            return steps; // невдалий
        }

        public void Print(string funcName)
        {
            Console.WriteLine($"\n[Відкрите хешування - Ланцюжки - {funcName}]");
            for (int i = 0; i < _size; i++)
            {
                Console.Write($"Ячейка {i}: ");
                foreach (var s in _data[i]) Console.Write($"[{s}] -> ");
                Console.WriteLine("null");
            }
        }
    }

    // --- 2. ЗАКРИТЕ ХЕШУВАННЯ ---
    // Підтримує лінійне І квадратичне зондування
    public class ClosedHashTable
    {
        private int _size;
        private Student[] _data;
        private const double A = 0.6180339887;

        public ClosedHashTable(int n)
        {
            _size = n;
            _data = new Student[n];
        }

        private int GetHash(string key)
        {
            double sum = 0;
            foreach (char c in key) sum += c;
            return (int)(_size * ((Math.Abs(sum) * A) % 1));
        }

        // Лінійне зондування: h(i) = (hash + i) mod N
        public void AddLinear(Student student)
        {
            int h = GetHash(student.LastName);
            for (int i = 0; i < _size; i++)
            {
                int index = (h + i) % _size;
                if (_data[index] == null || _data[index].IsDeleted)
                {
                    _data[index] = student;
                    return;
                }
            }
        }

        // Квадратичне зондування: h(i) = (hash + i*i) mod N
        public void AddQuadratic(Student student)
        {
            int h = GetHash(student.LastName);
            for (int i = 0; i < _size; i++)
            {
                int index = (h + i * i) % _size;
                if (_data[index] == null || _data[index].IsDeleted)
                {
                    _data[index] = student;
                    return;
                }
            }
        }

        public bool Delete(string lastName)
        {
            int h = GetHash(lastName);
            for (int i = 0; i < _size; i++)
            {
                int index = (h + i) % _size;
                if (_data[index] == null) return false;
                if (_data[index].LastName == lastName && !_data[index].IsDeleted)
                {
                    _data[index].IsDeleted = true;
                    return true;
                }
            }
            return false;
        }

        public int GetSearchStepsLinear(string lastName)
        {
            int h = GetHash(lastName);
            for (int i = 0; i < _size; i++)
            {
                int index = (h + i) % _size;
                if (_data[index] == null) return i + 1;
                if (_data[index].LastName == lastName && !_data[index].IsDeleted)
                    return i + 1;
            }
            return _size;
        }

        public int GetSearchStepsQuadratic(string lastName)
        {
            int h = GetHash(lastName);
            for (int i = 0; i < _size; i++)
            {
                int index = (h + i * i) % _size;
                if (_data[index] == null) return i + 1;
                if (_data[index].LastName == lastName && !_data[index].IsDeleted)
                    return i + 1;
            }
            return _size;
        }

        public void Print(string name)
        {
            Console.WriteLine($"\n[Закрите хешування - {name}]");
            for (int i = 0; i < _size; i++)
            {
                string info = _data[i] == null ? "порожньо" :
                    (_data[i].IsDeleted ? "видалено" : _data[i].ToString());
                Console.WriteLine($"[{i}]: {info}");
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            RunManualDemo();
            RunFullExperiment();
            Console.WriteLine("\nДослідження завершено.");
            Console.ReadKey();
        }

        static void RunManualDemo()
        {
            Console.WriteLine("=== ЕТАП 1: ТЕСТУВАННЯ НА СПИСКУ ГРУПИ ===");

            var group = new List<Student> {
                new Student("Куліш", 95), new Student("Васильєв", 88),
                new Student("Луцюк", 92), new Student("Казарцев", 60),
                new Student("Бондаренко", 85)
            };

            // Відкрите хешування — дві хеш-функції
            var openDiv = new OpenHashTable(5, false);  // метод ділення
            var openMul = new OpenHashTable(5, true);   // метод множення
            // Закрите хешування — два методи зондування
            var closedLin  = new ClosedHashTable(10);
            var closedQuad = new ClosedHashTable(10);

            foreach (var s in group)
            {
                openDiv.Add(s);
                openMul.Add(s);
                closedLin.AddLinear(new Student(s.LastName, s.Score));
                closedQuad.AddQuadratic(new Student(s.LastName, s.Score));
            }

            openDiv.Print("Метод ділення");
            openMul.Print("Метод множення");
            closedLin.Print("Лінійне зондування");
            closedQuad.Print("Квадратичне зондування");

            // Демонстрація пошуку і видалення
            Console.WriteLine("\n-- Вдалий пошук 'Луцюк' --");
            Console.WriteLine($"[Ділення]  кроків: {openDiv.GetSearchSteps("Луцюк")}");
            Console.WriteLine($"[Множення] кроків: {openMul.GetSearchSteps("Луцюк")}");
            Console.WriteLine($"[Лінійне]  кроків: {closedLin.GetSearchStepsLinear("Луцюк")}");
            Console.WriteLine($"[Квадр.]   кроків: {closedQuad.GetSearchStepsQuadratic("Луцюк")}");

            Console.WriteLine("\n-- Невдалий пошук 'НеІснує' --");
            Console.WriteLine($"[Ділення]  кроків: {openDiv.GetSearchSteps("НеІснує")}");
            Console.WriteLine($"[Множення] кроків: {openMul.GetSearchSteps("НеІснує")}");
            Console.WriteLine($"[Лінійне]  кроків: {closedLin.GetSearchStepsLinear("НеІснує")}");
            Console.WriteLine($"[Квадр.]   кроків: {closedQuad.GetSearchStepsQuadratic("НеІснує")}");

            Console.WriteLine("\n-- Видалення 'Казарцев' --");
            Console.WriteLine($"[Ділення]  : {(openDiv.Delete("Казарцев") ? "видалено" : "не знайдено")}");
            Console.WriteLine($"[Множення] : {(openMul.Delete("Казарцев") ? "видалено" : "не знайдено")}");
            Console.WriteLine($"[Лінійне]  : {(closedLin.Delete("Казарцев") ? "видалено" : "не знайдено")}");
        }

        static void RunFullExperiment()
        {
            Console.WriteLine("\n=== ЕТАП 2: ПОРІВНЯННЯ МЕТОДІВ (УСЕРЕДНЕНО 5 СЕРІЙ) ===");

            int tableSize = 1000;
            double[] alphas = { 0.5, 0.6, 0.7, 0.8, 0.9, 1.0 };
            Random rng = new Random();

            Console.WriteLine(new string('-', 115));
            Console.WriteLine($"{"Альфа",-6} | {"Ділення Вд.",-13} | {"Множення Вд.",-13} | {"ЛЗ Вд.",-13} | {"КвЗ Вд.",-13} | {"Ділення Нев.",-13} | {"ЛЗ Нев.",-13}");
            Console.WriteLine(new string('-', 115));

            foreach (var alpha in alphas)
            {
                double divSuccess = 0, mulSuccess = 0;
                double lzSuccess  = 0, kvzSuccess = 0;
                double divFail    = 0, lzFail     = 0;

                int series = 5;
                int testsPerSeries = 100;

                for (int s = 0; s < series; s++)
                {
                    var openDiv  = new OpenHashTable(tableSize, false);
                    var openMul  = new OpenHashTable(tableSize, true);
                    var closedLin  = new ClosedHashTable(tableSize);
                    var closedQuad = new ClosedHashTable(tableSize);

                    int n = (int)(tableSize * alpha);
                    var keys = new List<string>();

                    for (int i = 0; i < n; i++)
                    {
                        string k = "Key" + rng.Next(1000000) + i;
                        keys.Add(k);
                        openDiv.Add(new Student(k));
                        openMul.Add(new Student(k));
                        closedLin.AddLinear(new Student(k));
                        closedQuad.AddQuadratic(new Student(k));
                    }

                    for (int i = 0; i < testsPerSeries; i++)
                    {
                        string existKey   = keys[rng.Next(n)];
                        string missingKey = "Missing" + rng.Next(2000000, 3000000);

                        divSuccess += openDiv.GetSearchSteps(existKey);
                        mulSuccess += openMul.GetSearchSteps(existKey);
                        lzSuccess  += closedLin.GetSearchStepsLinear(existKey);
                        kvzSuccess += closedQuad.GetSearchStepsQuadratic(existKey);

                        divFail += openDiv.GetSearchSteps(missingKey);
                        lzFail  += closedLin.GetSearchStepsLinear(missingKey);
                    }
                }

                double t = series * testsPerSeries;
                string a = alpha >= 1.0 ? "1" : alpha.ToString("0.0");
                Console.WriteLine($"{a,-6} | {divSuccess/t,-13:F2} | {mulSuccess/t,-13:F2} | {lzSuccess/t,-13:F2} | {kvzSuccess/t,-13:F2} | {divFail/t,-13:F2} | {lzFail/t,-13:F2}");
            }

            Console.WriteLine(new string('-', 115));
        }
    }
}