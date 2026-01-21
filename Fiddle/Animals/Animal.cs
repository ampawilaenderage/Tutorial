using System.Xml.Linq;

namespace Fiddle.Animals
{
    /// <summary>
    /// A base class for animals
    /// </summary>
    public class Animal
    {
        /// <summary>
        /// Construct an animal with a name
        /// </summary>
        /// <param name="name">The animals name as a string. Shall not be Empty</param>
        /// <exception cref="ArgumentException">If name is empty this is thrown</exception>
        public Animal(string name)
        {
            this.Name = name;
        }

        /// <summary>
        /// backing field: name 
        /// </summary>
        private string _name;

        /// <summary>
        /// Name property
        /// </summary>
        public string Name
        {
            get => this._name;
            private set 
            {
                if (value.Trim().Length == 0)
                {
                    throw new ArgumentException("Animals shall not be created with empty name");
                }
                this._name = value; 
            }
        }
    }
}
