
using Fiddle.Animals;

namespace Fiddle
{

    /// <summary>
    /// Representant of the Scene ....
    /// </summary>
    public class Scene
    {
        /// <summary>
        /// The Scene Run starts the world
        /// </summary>
        public void Run()
        {
            Cat c = new Cat("Frisky");
            Dog d = new Dog("Fifi");
            Snail s = new Snail("Gerry");
            Elephant e = new Elephant("Rima");

            List<IAnimal> zooAnimals = [];

            zooAnimals.Add(c);
            zooAnimals.Add(d);
            zooAnimals.Add(s);
            zooAnimals.Add(e);

            foreach (IAnimal a in zooAnimals)
            {
                
            }
            
        }

    }
}
