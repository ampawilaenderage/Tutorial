


using System.Security.Cryptography.X509Certificates;

namespace Labeler
{
    internal class ConsoleChooser
    {
        private List<string> lines { get; set; } = new List<string>();
        private int yStart = 0;
        private int yHighlight = 0;

        public bool Escaped { get; private set; } = true;
        public int SelectedLineNr { get; private set; } = -1;
        public string? SelectedLineContent { get; private set; } = null;

        public ConsoleColor BackColor { get; set; } = ConsoleColor.Black;
        public ConsoleColor NormalTextColor { get; set; } = ConsoleColor.White;
        
        public ConsoleColor HighlightTextColor { get; set; } = ConsoleColor.Yellow;
        public ConsoleColor HighlightTextBackColor { get; set; } = ConsoleColor.DarkBlue;

        public ConsoleChooser(IEnumerable<string>? lines = null)
        {
            Action<int> a;

            this.init();
            this.SetData(lines);
        }

        private IEnumerable<string> genExampleData()
        {
            for (int i=0; i<3; i++)
            {
                yield return $"Line {i+1} Content";
            }
        }

        public void Run(ConsoleColor backColor = ConsoleColor.Black)
        {
            this.BackColor = backColor;
            this.init();

            // get the current console line (we need for selection)
            this.yStart = Console.GetCursorPosition().Top;
            this.yHighlight = 0;

            // be sure there are data!?
            if (this.lines.Count == 0) this.SetData();

            // print the content
            this.print();

            // let the user decide -> key reaction loop
            bool done = false;
            Console.CursorVisible = false;
            while (!done)
            {
                switch (Console.ReadKey(true).Key)
                {
                    case ConsoleKey.UpArrow: this.up(); break;
                    case ConsoleKey.DownArrow: this.down(); break;
                    case ConsoleKey.Escape: done = true; break;
                    case ConsoleKey.Enter: this.choose(); done = true; break;
                }
            }

            // leaving the current chooser will reset to a "default" console behavior
            Console.CursorVisible = true;
            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.Black;
        }

        private void init()
        {
            this.Escaped = true;
            this.SelectedLineContent = null;
            this.SelectedLineNr = -1;
        }

        private void choose()
        {
            this.Escaped = false;
            this.SelectedLineContent = this.lines[this.yHighlight];
            this.SelectedLineNr = this.yHighlight;
        }

        private void down()
        {
            if (this.yHighlight < this.lines.Count-1)
            {
                this.yHighlight++;
                this.print();
            }
        }

        private void up()
        {
            // check if we CAN really go up (and do if)
            if (this.yHighlight > 0)
            {
                this.yHighlight--;
                this.print();
            }
        }

        private void print()
        {
            Console.SetCursorPosition(0, this.yStart);
            for (int i = 0; i < lines.Count; i++)
            {
                var isHL = (i == this.yHighlight);
                var fc = isHL ? this.HighlightTextColor : this.NormalTextColor;
                var bc = isHL ? this.HighlightTextBackColor : this.BackColor;
                Console.BackgroundColor = bc;
                Console.ForegroundColor = fc;
                Console.WriteLine(lines[i]);
            }
        }

        public List<string> GetLines() => this.lines.ToList();

        internal void SetData(IEnumerable<string>? lines = null)
        {
            if (lines == null || lines?.Count()==0) lines = this.genExampleData();
            this.lines.Clear();
            this.lines.AddRange(lines);
        }
    }
}