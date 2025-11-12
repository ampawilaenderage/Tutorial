
using System.Text.RegularExpressions;

namespace Fiddle
{
    internal class Scene_RegExExampleDouble
    {
        public Scene_RegExExampleDouble()
        {
        }

        internal static int RunNumberTester()
        {
            int result = 0;
            
            var pattern = @"^(?<VZ>[+-]?)(?<GZ>\d+)(\.(?<NZ>\d+))?$";

            while (true)
            {
                Console.WriteLine();
                Console.Write("Teste mit Regex eine Zahl (x für ende): ");
                var userInput = Console.ReadLine() ?? "";
                if (userInput.Trim().ToLower() == "x") break;

                var m = Regex.Match(userInput, pattern);
                Console.WriteLine($"Match: value={m.Value}, success={m.Success}");
                if (m.Success)
                {
                    foreach (Group g in m.Groups)
                    {
                        Console.WriteLine($"Group detected: {g.Name}, Value={g.Value}");
                    }
                    var sVz = m.Groups["VZ"].Value;
                    var sGz = m.Groups["GZ"].Value;
                    var sNz = m.Groups["NZ"].Value;
                    if (sNz.Trim().Length == 0) sNz = "0";

                    Console.WriteLine($"VZ={sVz}, GZ={sGz}, NZ={sNz}");

                    // test rechnung, wir zählen einfach auf GZ und NZ +1 hoch jeweils.
                    var vz = (sVz == "-") ? -1 : 1;
                    var gz = int.Parse(sGz)*vz;
                    var nz = int.Parse(sNz)*vz;
                    Console.WriteLine($"auf gz und nz jeweils eins drauf gezählt gäbe die Zahl: {gz + 1}.{Math.Abs(nz + 1)}");
                }
            }
            return result;
        }
    }
}