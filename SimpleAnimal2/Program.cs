namespace SimpleAnimal2
{
    public class Program
    {
        /// <summary>
        /// this is my main
        /// </summary>
        /// <param name="args"></param>
        /// <returns>
        /// 0 : 0k
        /// -1: general internal error -> see exception message
        /// </returns>
        public static int Main(string[] args)
        {
            var scene = new Scene();
            return scene.Run();
        }
    }
}