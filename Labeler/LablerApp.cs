
using Figgle;
using Figgle.Fonts;

namespace Labeler
{
    internal class LablerApp
    {
        public LablerApp()
        {
        }

        internal void Run(ConsoleColor backColor = ConsoleColor.Black)
        {
            // init console - app starts ...
            Console.BackgroundColor = backColor;
            Console.Clear();
            Console.SetCursorPosition(0, 0);

            // todo: print a top tool label
            FiggleFont font = FiggleFonts.Slant;
            Console.WriteLine(font.Render("Labler V1.0"));

            var chooser = new ConsoleChooser();
            chooser.Run(backColor); // blocks until Enter or Escape 

            // our choosen data now "stuck" in the chooser object as props.
            Console.WriteLine($"Your choosen line #{chooser.SelectedLineNr} with content: {chooser.SelectedLineContent}");
        }
    }
}