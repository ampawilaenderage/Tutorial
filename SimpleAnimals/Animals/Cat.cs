namespace SimpleAnimals.Animals
{
    public class Cat : AnimalBase
    {
        /// <summary>
        /// Default constructor for a cat
        /// </summary>
        public Cat(string? name) : base(name)
        {
            this.Sound = "Miau";
        }

    }
}