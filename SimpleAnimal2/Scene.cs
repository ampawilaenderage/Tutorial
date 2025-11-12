
using SimpleAnimal2.Animals;

namespace SimpleAnimal2
{



    public class Scene
    {
        /// <summary>
        /// Default constructor überschreiben -> compiler macht jetzt keine Auto-Voodoo mehr!
        /// </summary>
        public Scene()
        {
        }

        /// <summary>
        /// Let run our model
        /// </summary>
        /// <returns></returns>
        public int Run()
        {

            // todo: testcode... continue here if you got your stuff :) and idea. and concept... :) have phun ;-)
            int result = 0;
            
            var dog = new Dog("Fifi");
            var cat = new Cat("Frisky");
            var snail = new Snail("Charly");
            var frog = new Frog("Unki");

            List<AnimalBase> list = new List<AnimalBase>();
            var dict = new Dictionary<int, string>();
            
            list.AddRange(dog, cat, snail, frog);

            /* manual loop example....
            for (int i = 0; i< list.Count; i++)
            {
                var animal = list[i];
                animal.Shout();
            }
            */

            // foreach loop example
            foreach (AnimalBase animal in list)
            {
                var test = animal as Snail;

                if (animal is Snail)
                {
                    Console.WriteLine($"Hm. I think we have a special guest now.... prodly presents {animal.Name}!");
                }

                // every animal shall shout now :)
                animal.Shout();
            }

            return result;
        }
    }
}