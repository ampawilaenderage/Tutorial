
using System.Collections;
using System.Text.RegularExpressions;
using System.Linq;
using System.Text;
using System.Runtime.CompilerServices;
using System.Diagnostics;

namespace Fiddle
{
    internal class Scene_XSprache
    {
        public Scene_XSprache()
        {
        }

        internal static int Run()
        {
            int result = 0;
            // b-sprache... simple? mal sehn.
            // was ist das...
            // bsp: Ich bin da -> Ibich bibin daba
            // aha... jeder vokal wird ausgetauscht. easy...

            // löffelsprache?
            // iliwich biliwin dalawa

            var nl = Environment.NewLine;
            var input = "Ich bin da";

            var output1 = createXSprache(input,"b","<v>");
            Console.WriteLine($"input: {input}{nl}output: {output1}");

            var output2 = createXSprache(input,"l","<v>w<v>");
            Console.WriteLine($"output: {output2}");

            var output3 = createXSprache(input, "x", "<v>ach<v>");
            Console.WriteLine($"output: {output3}");
            
            Console.WriteLine();
            return result;
        }

        private static string createXSprache(string input, string fillChar="l", string postfix="<v>w<v>")
        {
            string[] vocals = { "a", "e", "i", "o", "u", "ä", "ö", "ü" };
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < input.Length; i++)
            {
                var cs = input[i].ToString();
                var csl = cs.ToLower();
                StringBuilder sbChrSeq = new StringBuilder(cs);
                if (vocals.Contains(csl))
                {
                    var p = postfix.Replace("<v>", csl);
                    sbChrSeq.Append($"{fillChar}{p}");
                }
                sb.Append(sbChrSeq);
            }
            return sb.ToString();
        }
    }
}