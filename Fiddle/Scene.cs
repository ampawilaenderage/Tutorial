
using Fiddle.Animals;

namespace Fiddle
{

    /// <summary>
    /// Representant of the Scene ....
    /// </summary>
    public class Scene
    {
        public Scene() 
        {
            this.BerlinerZoo = new Zoo();
            var cat = new Cat("Frisky");
            var dog = new Dog("Barky");
            var snail = new Snail("Gerry");
            var eleph = new Elephant("Elmi");
            this.BerlinerZoo.AddAnimal(cat);
            this.BerlinerZoo.AddAnimal(dog);
            this.BerlinerZoo.AddAnimal(snail);
            this.BerlinerZoo.AddAnimal(eleph);
        }

        /// <summary>
        /// The Scene Run starts the world
        /// </summary>
        public void Run()
        {
            this.BerlinerZoo?.ShowAnimals();
        }

        public Zoo? BerlinerZoo { get; private set; } = null;
    }
}
