using System;
using System.Diagnostics;
using System.Linq;
using System.Collections.Generic;

class ChargingNetworkUltimate
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Random rand = new Random(42);
        int[] sizes = { 5000, 10000, 15000, 20000, 25000, 30000, 35000 };

        // ВИПАДОК 1: Рандомний масив
        Console.WriteLine("\n=== ВИПАДОК 1: Рандомний масив ===");
        Console.WriteLine($"{"К-сть",-8} | {"Бульбашка",12} | {"Вибором",12} | {"Вставками",12} | {"QuickSort",12}");
        Console.WriteLine(new string('-', 65));
        foreach (int n in sizes)
        {
            HashSet<int> s1 = new HashSet<int>(); while (s1.Count < n) s1.Add(rand.Next(1, n*10+100)); int[] d1 = s1.ToArray();
            HashSet<int> s2 = new HashSet<int>(); while (s2.Count < n) s2.Add(rand.Next(1, n*10+100)); int[] d2 = s2.ToArray();
            HashSet<int> s3 = new HashSet<int>(); while (s3.Count < n) s3.Add(rand.Next(1, n*10+100)); int[] d3 = s3.ToArray();
            HashSet<int> s4 = new HashSet<int>(); while (s4.Count < n) s4.Add(rand.Next(1, n*10+100)); int[] d4 = s4.ToArray();
            var sw = Stopwatch.StartNew();
            BubbleSort(d1); double t1 = sw.Elapsed.TotalMilliseconds;
            sw.Restart(); SelectionSort(d2); double t2 = sw.Elapsed.TotalMilliseconds;
            sw.Restart(); InsertionSort(d3); double t3 = sw.Elapsed.TotalMilliseconds;
            sw.Restart(); IterativeQuickSort(d4); double t4 = sw.Elapsed.TotalMilliseconds;
            Console.WriteLine($"{n,-8} | {t1,12:F4} | {t2,12:F4} | {t3,12:F4} | {t4,12:F4}");
        }

        // ВИПАДОК 2: Майже відсортований
        Console.WriteLine("\n=== ВИПАДОК 2: Майже відсортований ===");
        Console.WriteLine($"{"К-сть",-8} | {"Бульбашка",12} | {"Вибором",12} | {"Вставками",12} | {"QuickSort",12}");
        Console.WriteLine(new string('-', 65));
        foreach (int n in sizes)
        {
            int half = n / 2;
            HashSet<int> hs = new HashSet<int>(); while (hs.Count < half) hs.Add(rand.Next(1, n*10+100));
            int[] sorted = hs.ToArray(); Array.Sort(sorted);
            HashSet<int> hr = new HashSet<int>(); while (hr.Count < n-half) hr.Add(rand.Next(1, n*10+100));
            int[] d1 = sorted.Concat(hr.ToArray()).ToArray();
            int[] d2 = (int[])d1.Clone(); int[] d3 = (int[])d1.Clone(); int[] d4 = (int[])d1.Clone();
            var sw = Stopwatch.StartNew();
            BubbleSort(d1); double t1 = sw.Elapsed.TotalMilliseconds;
            sw.Restart(); SelectionSort(d2); double t2 = sw.Elapsed.TotalMilliseconds;
            sw.Restart(); InsertionSort(d3); double t3 = sw.Elapsed.TotalMilliseconds;
            sw.Restart(); IterativeQuickSort(d4); double t4 = sw.Elapsed.TotalMilliseconds;
            Console.WriteLine($"{n,-8} | {t1,12:F4} | {t2,12:F4} | {t3,12:F4} | {t4,12:F4}");
        }

        // ВИПАДОК 3: Багато дублікатів
        Console.WriteLine("\n=== ВИПАДОК 3: Багато дублікатів ===");
        Console.WriteLine($"{"К-сть",-8} | {"Бульбашка",12} | {"Вибором",12} | {"Вставками",12} | {"QuickSort",12}");
        Console.WriteLine(new string('-', 65));
        foreach (int n in sizes)
        {
            int[] d1 = Enumerable.Range(0, n).Select(_ => rand.Next(1, 11) * 10).ToArray();
            int[] d2 = (int[])d1.Clone(); int[] d3 = (int[])d1.Clone(); int[] d4 = (int[])d1.Clone();
            var sw = Stopwatch.StartNew();
            BubbleSort(d1); double t1 = sw.Elapsed.TotalMilliseconds;
            sw.Restart(); SelectionSort(d2); double t2 = sw.Elapsed.TotalMilliseconds;
            sw.Restart(); InsertionSort(d3); double t3 = sw.Elapsed.TotalMilliseconds;
            sw.Restart(); IterativeQuickSort(d4); double t4 = sw.Elapsed.TotalMilliseconds;
            Console.WriteLine($"{n,-8} | {t1,12:F4} | {t2,12:F4} | {t3,12:F4} | {t4,12:F4}");
        }

        Console.WriteLine("\nНатисніть Enter...");
        Console.ReadLine();
    }

    // ─── АЛГОРИТМИ — ПОЗА Main ───

    static void BubbleSort(int[] arr)
    {
        int n = arr.Length;
        for (int i = 0; i < n - 1; i++)
            for (int j = 0; j < n - i - 1; j++)
                if (arr[j] > arr[j + 1])
                    (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);
    }

    static void SelectionSort(int[] arr)
    {
        int n = arr.Length;
        for (int i = 0; i < n - 1; i++)
        {
            int min = i;
            for (int j = i + 1; j < n; j++)
                if (arr[j] < arr[min]) min = j;
            (arr[min], arr[i]) = (arr[i], arr[min]);
        }
    }

    static void InsertionSort(int[] arr)
    {
        for (int i = 1; i < arr.Length; i++)
        {
            int key = arr[i], j = i - 1;
            while (j >= 0 && arr[j] > key) { arr[j + 1] = arr[j]; j--; }
            arr[j + 1] = key;
        }
    }

    static void IterativeQuickSort(int[] arr)
    {
        Stack<int> stack = new Stack<int>();
        stack.Push(0);
        stack.Push(arr.Length - 1);
        while (stack.Count > 0)
        {
            int end = stack.Pop();
            int start = stack.Pop();
            if (start >= end) continue;
            int p = Partition(arr, start, end);
            if (p - 1 > start) { stack.Push(start); stack.Push(p - 1); }
            if (p + 1 < end) { stack.Push(p + 1); stack.Push(end); }
        }
    }

    static int Partition(int[] arr, int low, int high)
    {
        int pivot = arr[high], i = low - 1;
        for (int j = low; j < high; j++)
            if (arr[j] < pivot) { i++; (arr[i], arr[j]) = (arr[j], arr[i]); }
        (arr[i + 1], arr[high]) = (arr[high], arr[i + 1]);
        return i + 1;
    }
}