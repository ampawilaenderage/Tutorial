using MyLib.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Diverses
{
    public class AutomatUndRegexExample
    {
        public AutomatUndRegexExample() 
        {
            // ein parser... ist mindestens ein sog. "Akzeptor"
            // Akteptor ist ein spezialler Automat (FSM) der einfach etwas "akzeptiert".
            // tut er dann doch bisschen mehr, ist es hoppla ein parser usw...

            // was soll er erkennen?

            // kommazahlen.
            // Form beisp:
            // "-123.457" is das gültige zahl? evtl kann der uns die zahl auch gleich als double geben!?

            // d: zahl zw 0..9
            // [+-](d+)[.(d+)]


            // 1. bild+implementierung
            var input = "1"; // eingabeband...

            bool error, akzepted;
            input.SimpleParseDoubleString(out error, out akzepted);

            Console.WriteLine($"Akzeptor akzeptiert '{input}' als {akzepted} (error steht auf {error}).");


            // 2. RegEx (reguläre Austrücke)
            string pattern = @"^([+-]?)([0-9]+)(\.([0-9]+))?$";
            var regexAccept = Regex.IsMatch(input, pattern);
            Console.WriteLine($"Regex als Akzeptor mit pattern {pattern} akzeptiert input {input}: {regexAccept}");

            // 3. User darf mal...
            while (true)
            {
                Console.Write("Geben sie eine zahl zum prüfen an (x) für ende: ");
                var userInput = Console.ReadLine() ?? "";
                if (userInput == "x") break;

                Console.WriteLine($"Akzeptiert: {Regex.IsMatch(userInput, pattern)}");
            }
        }
    }
}
