namespace Labeler
{
    internal static class Header
    {
        public static readonly string Product = "Hersteller|Modell|Seriennummer";
        public static readonly string Person = "Vorname|Nachname|Geburtstag";
        public static readonly string Tech = "A|B|C|D|E";
    }
    internal class PrinterConfig
    {
        public int LabelWidth = 79;
        public Char BorderChar = '*';
        public string DelimStr = "|";
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            //ExampleUsage();
            var app = new LablerApp();
            app.Run();
        }

        private static void ExampleUsage()
        {
            PrintLabel(Header.Product, "Mazda|M4x Karre|SN6-7Maz-DA");
            PrintLabel(Header.Person, "Benny|Schreiber|21.07.78");
            PrintLabel(Header.Person, "Denis|Schmidt|23.06.73");
            PrintLabel(Header.Tech, "12.7''|7cm|holz|rot|fourn.");

            PrintLabel("SchrankNr|Inhalt", "[L]|Schrauben");
            PrintLabel("SchrankNr|Inhalt", "[R]|Mehl");
        }

        static PrinterConfig defaultPrinterConfig = new PrinterConfig();
        static void PrintLabel(string labelHeadCsv, string contentCsv)
        {
            var delimStr = defaultPrinterConfig.DelimStr;
            var borderChar = defaultPrinterConfig.BorderChar;
            var labelWidth = defaultPrinterConfig.LabelWidth;

            var delim = $" {delimStr} ";
            var line = new string(borderChar, labelWidth);
            var prefix = $"{borderChar} ";
            var postfix = $" {borderChar}";
            int innerW = labelWidth - (prefix.Length + postfix.Length);
            var tw = innerW / 2;


            string calcLabelLine(string lbl, string content, bool contentLeft=true)
            {
                var lw = tw; // left width is slightly different than right...
                var l = lbl.PadRight(lw);

                var rw = tw - delim.Length; // right width is slightly different (incl. delim)
                var r = contentLeft ? content.PadRight(rw) : content.PadLeft(rw);

                return $"{prefix}{l}{delim}{r}{postfix}";
            }
            void printLabelLine(string lbl, string content, bool contentLeft=true)
            {
                Console.WriteLine(calcLabelLine(lbl,content,contentLeft));
            }

            void printLabel(string labelCsv, string contentCsv, string delim="|")
            {
                var labels = labelCsv.Split(delim);
                var contents = contentCsv.Split(delim);

                Console.WriteLine(line);
                for (int i = 0; i < labels.Length; i++)
                {
                    printLabelLine(labels[i], contents[i]);
                }
                Console.WriteLine(line);
                Console.WriteLine();
            }
            
            printLabel(labelHeadCsv, contentCsv);

        }
    }

}
