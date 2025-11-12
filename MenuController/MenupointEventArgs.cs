
namespace NMenuController
{
    public class MenupointEventArgs : EventArgs
    {

        public bool Cancel { get; set; } = false;
        public Menupoint? Menupoint { get; set; } = null;
    }
}