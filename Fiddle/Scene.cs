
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
            Scene_RegExExampleEmail.RunEmailTester();
            return result;
        }
    }
}