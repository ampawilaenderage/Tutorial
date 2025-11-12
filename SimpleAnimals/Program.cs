using SimpleAnimals.Animals;

namespace SimpleAnimals
{
    public class Program
    {
        public static void Main()
        {
            Cat c = new Cat("Frisky");
            Dog d = new Dog("Fifi");
            Rat r = new Rat("Charly");
            Snail s = new Snail("Schnecki");

            d.Shout();
            c.Shout();
            r.Shout();
            s.Shout();
        }
    }
}