using System.Runtime.CompilerServices;

namespace Fiddle
{
    internal class Program
    {
        static int Main(String[] args)
        {
            // entry point
            var scene = new Scene();
            return scene.Run(args);
        }
    }
}
