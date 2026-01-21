using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Fiddle
{
    /// <summary>
    /// Our fiddle (testing) program...
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Main Entrypoint
        /// </summary>
        public static void Main()
        {
            var s = new Scene(); // das hier ist essenz des INIT's
            s.Run();
        }

    }
}