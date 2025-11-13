namespace NMenuController
{
    /// <summary>
    /// Menu-Streering Controller.
    /// With plugins you can steer the output/viewing, for default it uses console / commandline
    /// </summary>
    public class MenuController
    {
        /// <summary>
        /// default constructor
        /// </summary>
        public MenuController()
        {
            this.generateTestMenu();
            this.generateDefaultMenupoints();
        }

        /// <summary>
        /// public event
        /// </summary>
        public event EventHandler<MenupointEventArgs>? OnMenuSelected;

        /// <summary>
        /// Add your menupoints with the friendly help of a menu-point-definition.
        /// (text and shortcut combination)
        /// </summary>
        /// <param name="mps"></param>
        public void AddMenupoints(params Menupoint[] mps)
        {
            foreach (var m in mps)
            {
                this.menupoints.Add(m);
            }
        }

        /// <summary>
        /// Guess what :)
        /// </summary>
        public void Show(string prompt = "", bool printSorted = true)
        {
            // init: check params, prepare, etc...
            if (prompt.Trim().Length == 0) prompt = this.Prompt;

            // we try this... all helpers
            // we build up sth like this:
            // ["1bB"] => "1. Beep (bB)"
            // var menuShorts = new List<string>();
            // var menuPoints = new List<string>();

            // prepare menu printing (create a container we can use more easy - hopefully)
            /* OLD
            for (int i = 0; i < this.mpDefs.Count; i++)
            {
                var parts = this.mpDefs[i].Split("::");
                var menutext=parts[0];
                var shortcutlist = "";

                if (parts.Length > 1)
                {
                    //todo: später mal hier diese shortcuts als echte CSV (comma separated vector)... (a,b,c,d)
                    var sclcsv = parts[1];
                    shortcutlist = $"({sclcsv})";
                }

                menuShorts.Add(shortcutlist);
                menuPoints.Add(menutext);
            }
            */


            bool exiting = false;
            while (!exiting)
            {
                if (printSorted)
                {
                    this.menupoints.Sort((x, y) => x.Nr.CompareTo(y.Nr));
                }

                for (int i = 0; i < this.menupoints.Count; i++)
                {
                    var mp = this.menupoints[i];

                    var shortcutinfo = mp.Shortcuts;
                    if (shortcutinfo.Length > 0) shortcutinfo = $"({shortcutinfo})";

                    //todo: Also der Menüpunkt sollte sich schon selber drucken...
                    //todo: Diese cout sollte mal in eine extension method für "strings" => StringExtensions.cs 
                    this.cout($"{mp.Nr:D2}.) {mp.Text} {shortcutinfo}");
                }

                // separate menu with a newline...
                this.nl();

                // ask user for its input (hm. we use the configured prompt)
                this.cout(prompt, false);
                var userInput = (Console.ReadLine() ?? "").Trim();

                // compare users input with our menupoint-set...
                // either user entered a known number, or a known shortcut (a character)...
                var foundMenupoint = int.TryParse(userInput, out int id)
                    ? this.menupoints.FirstOrDefault(x => x.Nr == id)
                    : this.menupoints.FirstOrDefault(x => x.Shortcuts.Contains(userInput));

                if (foundMenupoint != null)
                {
                    var args = new MenupointEventArgs();
                    var handler = this.OnMenuSelected;
                    if (handler != null)
                    {
                        args.Menupoint = foundMenupoint;
                        handler(this, args);
                    }
                    if (!args.Cancel) foundMenupoint.Fire();
                    exiting = foundMenupoint.IsExitMenupoint;
                }
                else
                {
                    // todo: user hat keinen bekannten menüpunkt (nr oder shortcut) ausgewählt,
                    // vermutlich will er uns hacken, oder ärgern, oder er ist einfach .... schlauer wie wir.
                    // wollen wir höflich bleiben? hm... ja, ... laut boss sollen wir höflich bleben...
                    Console.WriteLine("Sehr geehrter user. Sie haben etwas eingegeben, mit dem ich nicht anfangen kann. Wären sie so freundlich... :)");
                }

            }
        }

        /// <summary>
        /// clear the menu, due when creating an default empty menu, we generate some menupoints,
        /// that you are able to show something little.
        /// And when this is disturbing (probably), after create, you may call clear :)
        /// </summary>
        public void Clear()
        {
            this.menupoints.Clear();
        }

        /// <summary>
        /// steuert Ausgabe
        /// </summary>
        /// <param name="text"></param>
        private void cout(string text = "", bool nl = true)
        {
            Console.Write(text);
            if (nl) Console.WriteLine();
            // logbuch zusätzlich pflegen möchlich..
        }

        /// <summary>
        /// just make a newline
        /// </summary>
        private void nl()
        {
            this.cout("", false);
        }

        /// <summary>
        /// menupoint definitions- field
        /// syntax: "<text>[::shortcutchars]"
        /// </summary>
        private readonly List<Menupoint> menupoints = new();

        /// <summary>
        /// This is the menu-controller magic... a modern enumerable
        /// </summary>
        // public IEnumerable<(Menupoint mp, int nr)> Menupoints
        // {
        //     get 
        //     {
        //         return from Menupoint m in this.menupoints
        //                select (m, this.menupoints.IndexOf(m) + 1);
        //     }
        // }

        /// <summary>
        /// The prompt for the menu - how or what to ask the user entering something.
        /// </summary>
        public string Prompt { get; set; } = "Your choice: ";

        /// <summary>
        /// These menupoints are ALWAYS here...
        /// If you not like it, call Clear after your construction.
        /// </summary>
        private void generateDefaultMenupoints()
        {
            var mp = new Menupoint(
                     nr: 99,
                     text: "Quit",
                     shortcuts: "Qq",
                     isExitMenupoint: true
            );

            this.AddMenupoints(mp);
        }

        /// <summary>   
        /// generate a small default menu to have one for testing...
        /// </summary>
        private void generateTestMenu()
        {
            this.AddMenupoints(new Menupoint
                (
                    nr: 1,
                    text: "Beep",
                    shortcuts: "b",
                    menupointAction: this.beep
                )
            );
        }

        /// <summary>
        /// a simple test beep method.
        /// </summary>
        public void beep()
        {
            var oldCol = Console.BackgroundColor;
            Console.BackgroundColor = ConsoleColor.White;
            Console.Clear();
            Thread.Sleep(250);
            Console.BackgroundColor = oldCol;
            Console.Clear();
            Console.Beep();
        }

    }
}