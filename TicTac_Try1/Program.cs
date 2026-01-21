namespace TicTac_Try1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // [ INIT BLOCK ]==================================================
            // [ global vars ]-------------------------------------------
            // init: collection of all our vars etc... plus initial values
            string[] WIN_COMBIS = { "012", "345", "678", "036", "147", "258", "048", "246" };
            var gBoard = new byte[9];
            Random rndGen = new Random();

            // [ local funcs ]------------------------------------------
            // "Lokale Funktionen" - helpers, doers....

            // all inits...
            void init()
            {
                initBoard();
            }
            void initBoard()
            {
                for (byte i = 0; i < gBoard.Length; i++)
                {
                    gBoard[i] = 0;
                }
            }
            void showTitle()
            {
                Console.WriteLine("Welcome to Tic Tac Toe...");
                Console.WriteLine();
            }
            void showBoard()
            {
                Console.WriteLine("BRD | IDX");
                Console.WriteLine("----+----");

                // for each value in our board...
                for (byte i = 0; i < gBoard.Length; i++)
                {
                    // show board (as 2d)...
                    var b = gBoard[i]; // shortcut for board's ith element...
                    var c = (b == 1) ? 'X' : (b == 2) ? 'O' : '-'; // cond. init

                    Console.Write(c); // write the char for the i'th field.
                    if ((i + 1) % 3 == 0)
                    {
                        Console.Write(" | ");
                        for (int j = i - 2; j < i + 1; j++) Console.Write(j);
                        Console.WriteLine(); // Carriage Return(!)
                    }
                }

                Console.WriteLine("----+----");
            }
            byte getWinner()
            {
                byte result = 0;
                // use win combination-indices
                // (012), (345), (678), (036), (147), (258), (048), (246)

                // foreach elem in win-combi, check board indexes are all same,
                // and return the first winning index
                for (int wci = 0; wci < WIN_COMBIS.Length; wci++)
                {
                    var combi = WIN_COMBIS[wci];
                    byte bi1 = (byte)(combi[0] - 0x30);
                    byte bi2 = (byte)(combi[1] - 0x30);
                    byte bi3 = (byte)(combi[2] - 0x30);
                    if ((gBoard[bi1] == gBoard[bi2])
                        && (gBoard[bi1] == gBoard[bi3])
                        && (gBoard[bi2] == gBoard[bi3])) result = gBoard[bi1];
                    if (result > 0) break;
                }
                return result;
            }
            void computerMove()
            {
                var rndIdx = -1;
                // todo: Can lead to endless looping...
                while (rndIdx < 0 && gBoard[rndIdx] != 0)
                {
                    rndIdx = rndGen.Next(0, 9);
                }
                gBoard[rndIdx] = 2;
            }
            void playerMove()
            {
                // todo: user enters crap? empty value? additional x for exit? looping?
                Console.Write("Enter idx: ");
                var userInput = Console.ReadLine() ?? "";
                var idx = userInput[0] - 0x30;
                gBoard[idx] = 1;
            }


            // [ Local vars ]-------------------------------------------
            // vars that are not "local function" visible

            // [ FLOW (RUN) ]==================================================
            //---- now we start "PAP" Flow :) (RUN)
            init();
            showTitle();

            // sim a winning situation...
            /*
            Console.WriteLine($"DEBUG: Before: getWinner = {getWinner()}");
            gBoard[2] = 2;
            gBoard[4] = 1;
            gBoard[6] = 2;
            showBoard();
            Console.WriteLine($"DEBUG: After : getWinner = {getWinner()}");
            */

            var winner = 0;
            while (true)
            {
                showBoard();
                playerMove();
                if ((winner = getWinner()) > 0) break; // todo: make method, due we also not check "draw"! => endless looping danger!
                computerMove();
                if ((winner = getWinner()) > 0) break;
            }

            Console.WriteLine($"Player {winner} has won. Congratulations!!! <3"); // todo: in a draw situation this is strange ;-)

            // [ ENDING.... ]==================================================
            // OUT - Exit - End -.... EV(A) Ausgabe usw.
            // we have no output - yet. here would be the place for it.
        }
    }
}
