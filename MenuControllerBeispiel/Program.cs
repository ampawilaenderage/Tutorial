namespace Tutorial
{
    using NMenuController;

    public static class Tutorial
    {
        public static void Main(string[] args)
        {
            // OOP
            // INIT : Ein Objekt aus einer Klasse (=Datentyp) erstellen/erzeugen "INSTANZIIEREN"
            var mc = new MenuController();
            mc.OnMenuSelected += Mc_OnMenuSelected;
            mc.Clear();

            mc.AddMenupoints(
                new Menupoint(1, "A", "a"),
                new Menupoint(22, "B", "b", () => { Console.WriteLine("B wurde ausgeführt trotz Canceling!?"); }),
                new Menupoint(3, "C", "c")
                );
            mc.AddMenupoints(new Menupoint(99, "Exit", "", null, true));

            // RUN : Mit dem Objekt interagieren (z.b. eine Methode aufrufen) ("Blockend")
            mc.Show(printSorted: false);

            // EXIT : Final unser Hauptprogramm beendet. => Prozess wird gleich geschlossen.
            // nothing to do yet
        }

        private static void Mc_OnMenuSelected(object? sender, MenupointEventArgs e)
        {
            Console.WriteLine("Event ausgelöst on menu selected, es wurde gewählt: " + e.Menupoint?.Text);

            // simulate a "cancel" situation - steered by event child
            if (e.Menupoint?.Nr == 22) e.Cancel = true;

        }
    }
}