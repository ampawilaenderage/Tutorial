using System.Diagnostics;

namespace SimpleAnimals.Animals
{
    public class AnimalBase
    {
        /// <summary>
        /// Base class constructor
        /// </summary>
        public AnimalBase(string? name = null)
        {
            this.Name = name;
        }

        public string Sound { get; protected set; } = "";
        public string? Name { get; private set; }

        /// <summary>
        /// get the reflective type's name as a string.
        /// </summary>
        public string TypeName => this.GetType().Name;

        /// <summary>
        /// This lets an animal do its configured Sound!
        /// </summary>
        public virtual void Shout()
        {
            var n = this.Name ?? "?Name?";
            Console.WriteLine($"{this.TypeName} {n}: {this.Sound}");
        }
    }
}