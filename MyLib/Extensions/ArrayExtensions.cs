using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyLib.Extensions
{
    public static class ArrayExtensions
    {
        public static void Show<T>(this T[] arr)
        {
            Console.WriteLine();
            Console.WriteLine("Array content:");
            Console.WriteLine("==============");
            for (int i = 0; i < arr.Length; i++) Console.WriteLine($"#{i}: |{arr[i]}|");
        }

    }
}
