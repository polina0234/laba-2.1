using System;
using System.Collections.Generic;
using System.Linq;

class Program
{ 
static void Main()
   {
    int[] numbers = { -5, 34, -2, 11, 67, -52, -99, 17 };
    Console.WriteLine("Початкова послідовність:" +string.Join(", ", numbers));
    var dodatni = numbers.Where(n => n > 0);
    Console.WriteLine("Додатні числа:" + string.Join(", ", dodatni));
   }
}
