using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
namespace MyLib.Extensions
{
    public static class StringExtensions
    {
        /// <summary>
        /// Give a string and use it as "userinput". Your text will end up (if not) with a ": ",
        /// so you not need really to care about that "ending".
        /// After that the user is prompted with Console.ReadLine, and its entry is given back
        /// </summary>
        /// <param name="prompt"></param>
        /// <returns>The input, the user gives us, on stdIn we catch the null and interprete it as "", the same happens if the user enters nothing, but just presses Enter.</returns>
        public static string AskUser(this string prompt)
        {
            var cleanedPrompt = prompt.Trim();
            if (!cleanedPrompt.EndsWith(": ")) cleanedPrompt = cleanedPrompt + ": ";
            Console.Write(cleanedPrompt);
            return (Console.ReadLine() ?? "").Trim(Environment.NewLine.ToCharArray());
        }

        /// <summary>
        /// Simple WriteLine Wrapper
        /// </summary>
        /// <param name="text">The text you want to print to the console (stdout)</param>
        /// <param name="NL">Shall we end with a newline (true) or not (false). Default: true</param>
        /// <param name="writeLineArgs">optional parameters for WriteLine</param>
        /// <returns></returns>
        public static string Cout(this string text, bool NL=true, params string[] writeLineArgs)
        {
            if (NL) Console.WriteLine(text,writeLineArgs); else Console.Write(text,writeLineArgs);
            return text;
        }

    }
}
