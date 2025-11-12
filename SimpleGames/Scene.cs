

using FIGlet;
using FIGlet.Utility;
using System.Runtime.InteropServices;
using static System.Net.Mime.MediaTypeNames;

namespace SimpleGames
{
    /// <summary>
    /// Main Scene for the situation.
    /// </summary>
    internal class Scene
    {

        /// <summary>
        /// Default constructor
        /// </summary>
        public Scene()
        {
            
        }

        /// <summary>
        /// Let a scene run
        /// </summary>
        /// <returns></returns>
        internal int Run()
        {
            // init
            int result = 0;

            // forever (until we break)...
            while (true)
            {
                // show menu and ask user ...
                var userDecision = this.showMenu();

                // special case - user pressed 0 -> means we want stop showing menu etc...
                if (userDecision == 0)
                {
                    break; // leaves the NEXT for,while,case scope
                }

                // related to users selection act...
                this.reactOnDecision(userDecision);
            }
            
            // return the result we have up to here.
            return result;
        }

        /// <summary>
        /// we do somthing depending on the given param
        /// </summary>
        /// <param name="userDecision">
        /// a number we react on.
        /// currently suppported 1,2,3 (RTFM) :)
        /// </param>
        private void reactOnDecision(int userDecision)
        {
            switch (userDecision)
            {
                case 1:
                {
                    this.diceGame(eDiceGameMode.PcThinks);
                    break;
                }
                case 2:
                {
                    this.diceGame(eDiceGameMode.UserThinks);
                    break;
                }
                case 3:
                {
                    this.diceCompetition();
                    break;
                }
                case 4:
                {
                    this.skat();
                    break;
                }
            } // switch
        } // !reactOnDecision

        
        /// <summary>
        /// we play a single skat...
        /// </summary>
        private void skat()
        {
            Console.WriteLine("Skat ist noch in Entwicklung. Bitte um Geduld.");
        }

        /// <summary>
        /// do a diceGame
        /// </summary>
        /// <param name="mode">true: pc thinks a number, false: we think of a number</param>
        private void diceGame(eDiceGameMode mode)
        {
            this.showGameHeader("Zahlenratespiel");
                        
            var player1 = new DicePlayer();

            // player 1 begins -> roll one dice (computer)
            var toGuessNumber = player1.Roll();
            Console.WriteLine("Player 1 würfelte...");

            bool done = false;
            while (!done)
            {
                // player 2 (we shall guess the rolled number)
                Console.Write("Raten sie, was gewürfelt wurde: ");
                var userAnswerLine = Console.ReadLine();
                var userAnswer = Convert.ToByte(userAnswerLine);

                // are we right?
                if (userAnswer == toGuessNumber)
                {
                    Console.WriteLine("Wow. Sie haben richtig geraten!");
                    done = true;
                    this.showWin();
                }
                else
                {
                    Console.WriteLine("Sorry, das war sie nicht, raten sie nochmal...");
                }

            }
        }

        /// <summary>
        /// something has won. Congrtulations... and wait untile a key is pressed.
        /// </summary>
        private void showWin()
        {
            var asciiArt = FIGdriver.DefaultFont.Render("YOU WON!");
            Console.Clear();
            Console.WriteLine(asciiArt);
            Console.WriteLine(asciiArt);
            Console.WriteLine(asciiArt);
            Console.WriteLine();
            Console.WriteLine("Taste für weiter...");
            Console.ReadKey();
        }

        /// <summary>
        /// shows a beautiful game header
        /// </summary>
        /// <param name="text"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void showGameHeader(string text)
        {
            var asciiArt = FIGdriver.DefaultFont.Render(text);
            Console.Clear();
            Console.WriteLine(asciiArt);
        }

        private void diceCompetition()
        {
            // how to make this :) -> use e.g. a structogram :)
            throw new NotImplementedException();
        }

        /// <summary>
        /// todo: DESCRIBE ME!!!
        /// </summary>
        /// <returns></returns>
        private int showMenu()
        {
            var result = 0;

            var ok = false;
            while (!ok)
            {
                Console.Clear();
                Console.WriteLine("1. Zahl raten");
                Console.WriteLine("2. Zahl raten lassen");
                Console.WriteLine("3. Um die Wette würfeln");
                Console.WriteLine("4. SKAT (featured)");
                Console.WriteLine("0. Exit");
                Console.WriteLine("");
                Console.Write("Bitte wählen sie: ");
                var userKey = Console.ReadKey().KeyChar;
                result = Convert.ToInt32(userKey)-0x30;

                ok = ((result >= 0) || (result <= 4));
                if (!ok)
                {
                    Console.WriteLine("Ungültige Eingabe.");
                }
            }

            return result;
        }

        /// <summary>
        /// one dice game needs special mode
        /// </summary>
        private enum eDiceGameMode
        {
            None = 0,
            PcThinks = 1,
            UserThinks = 2,
        }


    }
}