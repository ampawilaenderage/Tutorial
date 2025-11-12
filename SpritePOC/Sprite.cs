using System.Linq;

namespace SpritePOC
{
    public class Sprite
    {
        // kurz für = new List<byte>() -> (vor dem Constructor - Liste wird beim einlesen der class gleich mit instanziiert)
        // das readonly bezieht sich auf die Liste selbst, nicht darauf, dass die Liste (inhaltlich) verändert werden kann (!)
        private readonly List<byte> data = new();

        /// <summary>
        /// Get the Data as a readonly byte enumerable
        /// </summary>
        public List<byte> Data => this.data.ToList();

        /// <summary>
        /// (ext) default constructor
        /// </summary>
        public Sprite(params byte[] data)
        {
            // this.data = new List<byte>(data); Liste vor Constructor bereits angelegt... hier nicht mehr nötig.
            // aber... die Daten, die dem Konstruktor mitgegeben wurden, sollten schon in die Liste gefüllt werden...
            this.data.AddRange(data); // mit Add einen einzelnen Eintrag, mit AddRange eine "Menge"
        }

        /// <summary>
        /// Sprite (auf konsole) ausgeben.
        /// </summary>
        public void Print(bool gfxOnly=false)
        {
            Console.Clear();

            if (!gfxOnly)
            {
                this.PrintDataByteInfo();
            }

            this.PrintGfx();
        }

        /// <summary>
        /// print the gfx on console
        /// </summary>
        /// <seealso cref="GetGfxStr"/>
        /// <returns>the printed gfx</returns>
        public string PrintGfx(bool clr=true)
        {
            if (clr) Console.Clear();
            string result = this.GetGfxStr();
            Console.Write( result );
            return result;
        }

        /// <summary>
        /// get the sprite as * gfx as string
        /// </summary>
        public string GetGfxStr()
        {
            string result = "";

            // ... für jedes Byte in unserer data-liste (byte-liste)...
            for (int n = 0; n < this.data.Count; n++)
            {
                // wir holen uns das n-te byte in die variable b...
                var b = this.data[n];

                // für jede bi-te Stelle, stellen wir eine UND-Maske her und prüfen,
                // ob da ein bit an der bi-ten Stelle sich befindet...
                // ...das ist dann der Fall, wenn die Maske selbst herauskommt...
                // => bit-AND als Bit-Filter. (Hier eine Art bit-Scanner)

                // Schleife für bit 7 bis bit 0 (incl)...
                for (int bi = 7; bi >= 0; bi--)
                {
                    // UND-Maske herstellen... bi-mal eine 1 "hoch shiften" - 0 wird rechts nachgeschoben!
                    byte mask = (byte)(1 << bi); // << 0 -> Wert bleibt => kein mal Schieben!

                    // Maskiert (filtert) uns die aktuelle mask ein bit an der bi-ten stelle raus, is da ein bit gesetzt.
                    if ((b & mask) == mask) // Mask kommt raus, also is da ein bit gesetzt... pixel da.
                    {
                        // wert AND mask == MASK -> die bits der MASK sind gesetzt gewesen...
                        result += '*';
                    }
                    else
                    {
                        // die AND-Mask hat alles eliminiert, also ist b&mask == 0 -> da war wohl kein bit im original...
                        result+=' ';
                    }
                } // bit-loop
                // alle bits verarbeitet, jetzt in die nächste Zeile...
                result += Environment.NewLine;
            } // data-byte loop

            return result;
        }

        /// <summary>
        /// print our data bytes as hex on console...
        /// </summary>
        public void PrintDataByteInfo()
        {
            Console.Write($"Data-Bytes: | ");
            // ... for all data-bytes...
            for (int n = 0; n < this.data.Count; n++)
            {
                string sHex = this.data[n].ToString("X2");
                Console.Write($"0x{sHex} | ");
            }

            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("Graphische ASCII Darstellung:");
        }

        /// <summary>
        /// Manipulate Data byte n with XOR given xor-mask
        /// </summary>
        /// <param name="byteNr"></param>
        /// <param name="xorMask"></param>
        public bool XOR(int byteNr, byte xorMask)
        {
            // init - eraly exit with failure if input is crap...
            if (byteNr == 0 || byteNr > this.data.Count) return false;

            this.data[byteNr] ^= xorMask;

            return true; // up to here it worked. => true.
        }

        /// <summary>
        /// Manipulate Data byte n with OR given or-mask
        /// </summary>
        /// <param name="byteNr"></param>
        /// <param name="orMask"></param>
        public bool OR(int byteNr, byte orMask)
        {
            // init - eraly exit with failure if input is crap...
            if (byteNr == 0 || byteNr > this.data.Count) return false;

            this.data[byteNr] |= orMask;

            return true; // up to here it worked. => true.
        }

        /// <summary>
        /// Enum -> einfach benamste int32
        /// </summary>
        public enum eGatter
        {
            None = 0,
            AND = 1,
            OR = 2,
            XOR = 3,
        }

        public bool Gatter(eGatter gatter, int byteNr, byte mask)
        {
            // init - eraly exit with failure if input is crap...
            if (byteNr == 0 || byteNr > this.data.Count) return false;

            switch(gatter)
            {
                case eGatter.AND:
                {
                    this.data[byteNr] &= mask;
                    break;
                }
                case eGatter.OR:
                {
                    this.data[byteNr] |= mask;
                    break;
                }
                case eGatter.XOR:
                {
                    this.data[byteNr] ^= mask;
                    break;
                }
            }

            return true; // up to here it worked. => true.
        }

        public override string ToString()
        {
            var nl = Environment.NewLine;
            // todo: Also PrintGfx druckt, gibt uns aber kein string heraus, wäre schon praktisch hier. => PrintGfx partizipiert einer methode die uns ein string herstellt -> kann auch diese hier sein, und PrintGfx würde nur ToString() verwenden...?
            return "so sieht mein Sprite aus, wenn es als string intepretiert werden soll.";
        }
        // todo: Dont repeat this manipulation method-contents... we want to have one bitChange method and give the operation as a symbolic parameter....
    }
}