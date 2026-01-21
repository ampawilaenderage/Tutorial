namespace Schaltjahr
{
    // todo: MS Datetime .NET ends 9999 (greg.Cal ends) :) - what is fastest? - hint: c++ also uses that mod variant. Check method call vs variable
    internal class Program
    {
        static bool isLeap2(int y)
        {
            if (y % 400 == 0)
            {
                return true;
            }
            else
            {
                if (y % 100 == 0)
                {
                    return false;
                }
                else
                {
                    return (y % 4 == 0);
                }
                ;
            };
        }

        static bool isLeap(int y) => (y % 400 == 0) || ((y % 100 != 0) && (y % 4 == 0));
        static void Main(string[] args)
        {
            int max = 3001;
            for (int y = 1; y < max; y++)
            {
                if (DateTime.IsLeapYear(y) && (!isLeap(y) || !isLeap2(y)))
                {
                    Console.WriteLine($"Year {y} unclear");
                }
                if (y % 100 == 0) Console.WriteLine($"Progress... {(double)y / (double)max:F2}");
            }
        }
    }
}
