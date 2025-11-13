namespace NMenuController
{
    public class Menupoint
    {
        public Menupoint
            (   
              int nr
            , string text
            , string shortcuts
            , Action? menupointAction = null
            , bool isExitMenupoint = false
            )
        {
            this.Text = text;
            this.Shortcuts = shortcuts;
            this.MenupointAction = menupointAction;
            this.IsExitMenupoint = isExitMenupoint;
            this.Nr = nr;
        }

        public void Fire()
        {
            this.MenupointAction?.Invoke();
        }

        public string Text { get; private set; } = "";
        public string Shortcuts { get; private set; } = "";
        public Action? MenupointAction { get; private set; } = null;
        public bool IsExitMenupoint { get; private set; } = false;
        public int Nr { get; private set; } = -1;
    }
}