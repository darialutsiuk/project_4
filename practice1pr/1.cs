using System;
using System.Collections.Generic;
using System.IO;

//Ввести строки з файлу, записати в список.
//Вивести строки у файл у зворотному порядку.


string file  = @"C:\Users\Admin\RiderProjects\practice1pr\practice1pr\NewFile1.txt";


List<string> lines = new List<string>();

foreach (string line in File.ReadAllLines(file))
{
    lines.Add(line);
}

Console.WriteLine("    До   ");
foreach (string line in lines)
    Console.WriteLine(line);

lines.Reverse();

Console.WriteLine("\n   Після   ");
foreach (string line in lines)
    Console.WriteLine(line);

File.WriteAllLines(file, lines);

