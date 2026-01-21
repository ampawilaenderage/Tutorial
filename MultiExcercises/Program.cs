using System;
using System.Diagnostics;
using MyLib.Extensions;

namespace MultiExcercises
{
    internal class Program
    {
        /// <summary>
        /// Main entrypoint.
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            //Excercise_1();
            //Excercise_2();
            Excercise_3(n: 20, output: true);
            "--------------------------".Cout();
            Excercise_4(n: 20);
        }

        /// <summary>
        /// Erstellen Sie ein Programm "Daten" mit folgendem Ablauf:
        /// Erzeugen Sie ein Array mit 10 ganzzahligen Elementen.
        /// Geben Sie alle Elemente des Arrays auf dem Bildschirm aus.
        /// </summary>
        private static void Excercise_1()
        {
            var intArr = new int[10];
            // for (int i = 0; i < intArr.Length; i++) intArr[i] = 0;
            intArr[3] = 42;

            //foreach (int e in intArr) Console.WriteLine($"intArr-Entry: {e}");

            // old: for (int i = 0; i < intArr.Length; i++) Console.WriteLine($"#{i}: {intArr[i]}");
            intArr.Show();

        }

        /// <summary>
        /// Es erfolgt zuerst eine Abfrage, wieviele Daten erfasst werden sollen.
        /// Es wird ein entsprechend großes String-Array erzeugt.
        /// Nun werden alle Daten abgefragt und im Array gespeichert.
        /// Abschließend werden alle Daten des Arrays ausgegeben.
        /// </summary>
        private static void Excercise_2()
        {
            var dataCount = 0;
            var sDataCount = "";

            // endlessly...(!)
            while (true)
            {
                sDataCount = "Wieviel Daten sollen erfasst werden".AskUser();

                if (int.TryParse(sDataCount, out dataCount) && dataCount > 0)
                {
                    break; // here we break, if user enteres valid int..
                }
                else
                {
                    "Ungültige Eingabe. Bitte Ganzahl >0 eingeben.".Cout();
                }
            }
            $"DEBUG: User entered: {sDataCount}, we converted to int: {dataCount}".Cout();
            "".Cout();

            "Creating array...".Cout();
            var sArr = new string[dataCount];

            "Ask for data...".Cout();
            var userInput = "";
            for (int i = 0; i < sArr.Length; i++)
            {
                userInput = $"Data for entry #{i} (x for exit)".AskUser();
                if (userInput.Trim().ToLower() == "x") break;
                sArr[i] = userInput;
            }

            sArr.Show();
        }

        /// <summary>
        /// This is Excercise 3, but we try use our IsPrime-Extension we coded in "MyLib"
        /// </summary>
        private static void Excercise_4(uint n)
        {
            // run / calc - phase
            Stopwatch sw = new Stopwatch();
            sw.Restart();
            sw.Start();

            // generate prime numbers up to "n" (inclusively)
            for (uint i = 3; i <= n; i += 2)
            {
                // check if i is prime... :)
                bool prim = i.IsPrime();
                if (prim) i.ToString().Cout();
            }

            sw.Stop();

            $"Check prime rän :) {sw.ElapsedMilliseconds} ms".Cout();

        }

        /// <summary>
        /// Check for n primes :)
        /// </summary>
        /// <param name="n"></param>
        /// <param name="output"></param>
        private static void Excercise_3(uint n, bool output = true)
        {

            // Init phase...
            if (n < 2)
            {
                "<2 => no prime can be found.".Cout();
                return;
            }
            // special cases...
            if (n == 2)
            {
                n.ToString().Cout();
                return;
            }

            // run / calc - phase
            Stopwatch sw = new Stopwatch();
            sw.Restart();
            sw.Start();

            // generate prime numbers up to "n" (inclusively)
            for (uint i = 3; i <= n; i += 2)
            {
                // check if i is prime... :)
                bool prim = true; // Fahne -> Semaphore
                uint max = (uint)Math.Sqrt(i);
                for (uint j = 2; j <= max; j++)
                {
                    if (i % j == 0)
                    {
                        // definately not a prime!
                        prim = false;
                        break; // we not need to continue for this number i -> excluded it from primes!
                    }

                }

                // up to here, we can check our semaphore, and output if it's prime
                if (prim && output) i.ToString().Cout();
            }

            sw.Stop();

            if (output) $"Check prime rän :) {sw.ElapsedMilliseconds} ms".Cout();
        }
    }
}

