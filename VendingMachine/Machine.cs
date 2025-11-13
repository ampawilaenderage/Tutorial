

using NMenuController;
using System.Reflection.Emit;

namespace Vending
{
    internal class Machine
    {
        public Machine(string header="Vending Machine V1.0")
        {
            this.Header = header;
            this.initMenu();
        }

        public float MoneyAmount { get; set; } = 0f;
        public string Display { get; set; } = "0.00 Eur";

        /// <summary>
        /// Initialize the Menu controller and define our menupoints.
        /// </summary>
        private void initMenu()
        {
            this.mc.Clear();
            this.mc.AddMenupoints
                (
                    new Menupoint(1, "Insert money", "i", this.maInsertMoney, isExitMenupoint:false),
                    new Menupoint(99, "Exit", "xq", this.maDoExit, isExitMenupoint: true)
                );
        }

        /// <summary>
        /// Menu-Action that exits the machine's main-loop (run)
        /// </summary>
        private void maDoExit()
        {
            this.Exiting = true;
        }

        /// <summary>
        /// Menu-Action for simulating user inputs money into the machine...
        /// </summary>
        private void maInsertMoney()
        {
            Console.WriteLine("INSERT MONEY...");
            Console.ReadLine();
        }

        /// <summary>
        /// A menu controller universal component...
        /// </summary>
        private MenuController mc = new();

        /// <summary>
        /// When set this to true, then the run-main-loop ends.
        /// </summary>
        public bool Exiting { get; private set; } = false;

        /// <summary>
        /// this header is shown above the menu component ( we beauty :)
        /// </summary>
        public string Header { get; private set; }

        /// <summary>
        /// Machine's main loop
        /// </summary>
        public void Run()
        {
            // while we not in exit we run...
            while (!this.Exiting)
            {
                // do the menu stuff (blocking)
                this.doMenu();
            }

            // before we leave all, we say good bye or give kind info.
            Console.WriteLine("End.");
            Console.WriteLine();
        }

        /// <summary>
        /// do / execute the menu (implies print a header)
        /// </summary>
        private void doMenu()
        {
            Console.Clear();
            Console.WriteLine();
            Console.WriteLine("------------------------------------------------------");
            Console.WriteLine(this.Header);
            Console.WriteLine("------------------------------------------------------");
            this.showDisplay();
            this.showMenu(); // blocking!
        }

        /// <summary>
        /// let the display component be shown...
        /// </summary>
        private void showDisplay()
        {
            int dispW = 28;
            Console.WriteLine("+------------------------------+");
            Console.WriteLine($"| {this.Display.PadRight(dispW,'.')} |");
            Console.WriteLine("+------------------------------+");
        }

        /// <summary>
        /// wrap the showmenu from our menu-controller...
        /// </summary>
        private void showMenu()
        {
            this.mc.Show(printSorted: false);
        }

    }
}