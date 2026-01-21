using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyLib.Extensions
{
    public static class IntExtensions
    {
        public static bool IsPrime(this int i) => IsPrime((ulong)i);
        public static bool IsPrime(this uint i) => IsPrime((ulong)i);
        public static bool IsPrime(this byte i) => IsPrime((ulong)i);
        public static bool IsPrime(this sbyte i) => IsPrime((ulong)i);
        public static bool IsPrime(this short i) => IsPrime((ulong)i);
        public static bool IsPrime(this ushort i) => IsPrime((ulong)i);
        public static bool IsPrime(this ulong n)
        {
            bool result = true; // Fahne -> Semaphore -> as result, if we dont "neglect" n as prime, we assume it is one.

            // Init phase...
            if (n < 2)
            {
                "<2 => no prime can be found.".Cout();
                return false;
            }
            // special cases...
            if (n == 2)
            {
                n.ToString().Cout();
                return true;
            }

            // run / calc - phase
            Stopwatch sw = new Stopwatch();
            sw.Restart();
            sw.Start();

            // check if n is prime... :)
            uint max = (uint)Math.Sqrt(n);
            for (uint j = 2; j <= max; j++)
            {
                if (n % j == 0)
                {
                    // definately not a prime!
                    result = false;
                    break; // we not need to continue for this number i -> excluded it from primes!
                }

            }

            sw.Stop();
            return result;
        }
    }
}
