
using Fiddle.Animals;

namespace Fiddle
{
    public class Zoo
    {
        public Zoo() 
        {
        }

        internal void ShowAnimals()
        {
            foreach (Animal a in this.AnimalList)
            {
                // todo: create an string-info in animal later
                Console.WriteLine($"Zooanimal: Name={a.Name} (vgl. tostring: {a})");
            }
        }

        public void AddAnimal(Animal a)
        {
            // todo: BAD Design (up to now) - make an private list, and a GetAnimals, and an Add Animals, and the Zoo reacts like a List (consider use IList<Animal>)
            this._animalList.Add(a);
        }

        private List<Animal> _animalList = new();
        public List<Animal> AnimalList 
        {
            get
            {
                // trick: toArray clones our list,
                // and toList helps to get our callee a List :)
                return this._animalList.ToArray().ToList();
            }
        }
    }
}