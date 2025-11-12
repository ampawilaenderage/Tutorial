namespace Events
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var s = new Scene();

            s.OnGetValue += S_OnGetValue;
            s.OnBeforeSetValue += S_OnBeforeSetValue;
            s.OnAfterSetValue += S_OnAfterSetValue;

            s.Run();
        }

        private static void S_OnSomethingHappens(object? sender, EventArgs e)
        {
            // sender ist ... WER HAT GERUFEN!?
            // und die args? hm. k.A was für ein Schlamper hier anruft!.... könnte der handler da hinten mal richtige infos reinlegen?
            // => JA kann er ... musst es nur machen!
        }

        private static void S_OnAfterSetValue(object? sender, PropAccessEventArgs<int> e)
        {
            Console.WriteLine($"Main ONAFTERSET: {e}");
        }

        private static void S_OnBeforeSetValue(object? sender, PropAccessEventArgs<int> e)
        {
            Console.Write($"Main ONBEFORESET: {e} - Zulassen? (y/n): ");
            e.Cancel = (Console.ReadLine() ?? "").Trim().ToLower() == "n";
        }

        private static void S_OnGetValue(object? sender, PropAccessEventArgs<int> e)
        {
            Console.WriteLine($"Main ONGET: {e}");
        }
    }
}
