using System.Diagnostics;

namespace SpritePOC
{
    class Program
    {
        static int Main(string[] args)
        {
            int result = 0;

            // eine (erste) Möglichkeit: Sprite incl. Daten-Bytes anlegen...
            // => Konstruktor erlaubt beliebig viele Bytes angeben zu können...
            Sprite testSprite = new(0x3c, 0x42, 0x81, 0xa5, 0x81, 0xbd, 0x42, 0x3c);
            testSprite.PrintDataByteInfo();
            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Bitte <ENTER> drücken um die show zu starten :)");
            Console.ReadLine();
            Console.ResetColor();

            //todo: zweite Möglichkeit: Wir wollen einfach nach dem Anlegen bytes setzen, und nutzen für den Konstruktor auch diesen "Setter"

            //todo: Wir wollen das Bild gezielt pixel-Manipulieren und sehen für das i-te byte bit-Manipulatoren vor.

            byte leftEyeMask = 0x20;
            byte rightEyeMask = 0x04;
            byte byteNr = 3;
            Console.WriteLine(testSprite);
            Thread.Sleep(1000);

            // linkes Auge kippen... n mal (z.bsp)
            for (int i = 0; i < 3; i++)
            {
                //testSprite.XOR(byteNr, leftEyeMask); // XOR Kippen mit Maske, oder auch vergleicher => 0 wenn gleich, 1 wenn ungleich
                testSprite.Gatter(Sprite.eGatter.XOR, byteNr, leftEyeMask);
                testSprite.PrintGfx();
                Thread.Sleep(2000);
            }

            // rechtes Auge kippen
            //testSprite.XOR(byteNr, rightEyeMask); // XOR Kippen mit Maske, oder auch vergleicher => 0 wenn gleich, 1 wenn ungleich
            testSprite.Gatter(Sprite.eGatter.XOR, byteNr, rightEyeMask);
            testSprite.PrintGfx();
            Thread.Sleep(2000);
             
            // beide Augen auf! (Masken ver-odern möglich aber BITWISE!)
            testSprite.OR(byteNr, (byte)(leftEyeMask | rightEyeMask)); // todo: Diese geht, nur unsere Gattermethode macht zicken!!!
            //testSprite.Gatter(Sprite.eGatter.OR, byteNr, (byte)(leftEyeMask|leftEyeMask)); //todo: Gatter spinnt? was übersehn?
            testSprite.PrintGfx();
            Thread.Sleep(3000);
            
            return result;
        }
    }
}