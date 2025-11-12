using System.Runtime.CompilerServices;

namespace Fiddle
{
    internal class Program
    {
        static int Main(String[] args)
        {
            // entry point to OO....
            var scene = new Scene();
            return scene.Run(args);
        }
    }
}
