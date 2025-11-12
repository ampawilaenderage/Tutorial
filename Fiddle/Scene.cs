
namespace Fiddle
{
    internal class Scene
    {
        public Scene()
        {
        }

        internal int Run(string[] args)
        {
            int result = 0;

            // example 1:
            //Scene_RegExExampleDouble.RunNumberTester();

            // example 2:
            Scene_RegExExampleEmail.RunEmailTester();

            return result;
        }
    }
}