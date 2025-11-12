namespace TierSimulation
{
    static class Program
    {
        static void Main()
        {
            var scene = new Scene(); // legt an und ruft gleich das init
            scene.Run();
            scene.Exit();
        }
    }
}