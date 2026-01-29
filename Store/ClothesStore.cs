
using System.Globalization;

namespace Store
{
    public class ClothesStore
    {
        public const string DEFAULT_DB_FILE_NAME = "db.txt";

        /// <summary>
        /// Constructor
        /// </summary>
        public ClothesStore()
        {
            this.warez = new List<Ware>();
            this.readOutData();
        }

        /// <summary>
        /// Print the content of our store to console (stdout)
        /// </summary>
        public void Print()
        {
            foreach (Ware w in this.warez)
            {
                w.Print();
            }
        }

        /// <summary>
        /// read out data out of the given filename
        /// </summary>
        /// <param name="filename">The data file is a simple cvs file...</param>
        private void readOutData(string filename = DEFAULT_DB_FILE_NAME)
        {
            // datei öffnen
            var sr = new StreamReader(filename);

            // liste leer machen...
            this.warez.Clear();
            
            // datei auslesen und liste füllen
            bool readoutDone = false;
            while(!readoutDone)
            {
                var line = sr.ReadLine();
                if (line == null)
                {
                    readoutDone = true;
                }
                else
                {
                    line = line.Trim();
                    if (line.Length == 0) continue;
                    if (line.StartsWith('#') || line.StartsWith(';')) continue;

                    var part = line.Split(',');
                    var name = part[0].Trim();
                    var preis = float.Parse(part[1].Trim(), CultureInfo.GetCultureInfo("en-US"));
                    var rabatt = float.Parse(part[2].Trim(), CultureInfo.GetCultureInfo("en-US"));

                    var w = new Ware(name, preis, rabatt);
                    this.warez.Add(w);
                }
            }

            // datei schliessen
            sr.Close();
        }

        private void writeOutData(string filename = DEFAULT_DB_FILE_NAME)
        {
            // datei öffnen

            // liste durchgehen und als csv raus schreiben. (tipp foreach haha!)
        }

        /// <summary>
        /// private list containing all wares in our store. ( simulating a data-base or a data-store )
        /// </summary>
        private List<Ware> warez { get; set; }

        /// <summary>
        /// let the shop run
        /// </summary>
        /// <returns></returns>
        internal int Run()
        {
            int result = 0;
            this.Print();
            return result;
        }
    }
}