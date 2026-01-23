namespace Fiddle.Animals
{
    /// <summary>
    /// A cat is a special animal
    /// </summary>
    public class Cat : Animal, IAnimal
    {
        /// <summary>
        /// Cat constructor
        /// </summary>
        /// <param name="name"></param>
        public Cat(string name) : base(name)
        {
        }
    }
}
