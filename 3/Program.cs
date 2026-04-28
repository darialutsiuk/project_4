using System;
using System.Collections.Generic;
using System.Linq;
//Дана послідовність цілих чисел. Витягти з неї всі парні від'ємні числа,
//помінявши порядок витягнутих чисел на зворотний. (2)

class Program
{
    static void Main()
    {
        List<int> numbers = new List<int> { 3, -4, 7, -2, -6, 5, -8, 1, -3, 10, -12 };

        Console.WriteLine("   Початкова послідовність  ");
        Console.WriteLine(string.Join(", ", numbers));
        
        List<int> result = numbers
            .Where(x => x < 0 && x % 2 == 0)
            .Reverse()
            .ToList();

        Console.WriteLine("\n   Парні від'ємні числа у зворотному порядку   ");
        Console.WriteLine(string.Join(", ", result));
        //rrrrr
    }
}
