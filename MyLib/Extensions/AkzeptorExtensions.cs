using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyLib.Extensions
{
    public static class AkzeptorExtensions
    {
        public static void SimpleParseDoubleString(this string input, out bool error, out bool akzepted, bool akzeptDouble=true)
        {

            // Automaten:
            // Schalte zustand und in jedem das zeichen

            error = false;
            akzepted = false;
            var s = 0; // zustand - state s
            for (int i = 0; i < input.Length; i++) // zeichen i vom eingabeband (index vom string) aktuelle analyseposition
            {
                var c = input[i]; // aktuelles char.
                var isDigit = c >= '0' && c <= '9';
                
                switch (s)
                {
                    case 0:
                    {
                        if (isDigit)
                        {
                            s = 3;
                        }
                        else
                        {
                            switch (c)
                            {
                                case '-': s = 1; break;
                                case '+': s = 2; break;
                                default: error = true; break;
                            }
                        }
                        break;
                    }
                    case 1:
                    {
                        if (isDigit) s = 3; else error = true;
                        break;
                    }
                    case 2:
                    {
                        if (isDigit) s = 3; else error = true;
                        break;
                    }
                    case 3:
                        if (isDigit)
                        {
                            s = 3;
                        }
                        else
                        {
                            if (!akzeptDouble)
                            {
                                error = true;
                            }
                            else
                            {
                                switch (c)
                                {
                                    case '.': s = 4; break;
                                    default: error = true; break;
                                }
                            }
                        }
                        break;
                    case 4:
                        if (isDigit) s = 3; else error = true;
                        break;
                }

                // check end-state
                akzepted = s == 3;

                // check error..
                if (error)
                {
                    akzepted = false;
                    break;
                }
            }
        }
    }
}
