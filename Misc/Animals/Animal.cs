using System.Xml.Linq;

namespace Fiddle.Animals
{
    /// <summary>
    /// A base class for animals
    /// </summary>
    public class Animal : IAnimal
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
        private string stringRepresentation 
        { 
            get 
            {
                var t = this.GetType();
                return $"Type: {t.FullName} | Name: {this.Name}";
            } 
        }

        private string? _name;
        /// <summary>
        /// Name property
        /// </summary>
        public string Name
        {
            get => this._name ?? throw new InvalidDataException("Accidentially name is null -> program structural error! Coder if you see that you made a stupid mistake! and now you are hopefully interested in that THIS message NEVER occurs at your customer. It will not if you work an a real architect. Blame yourself now!");
            private set
            {
                if (value.Trim().Length == 0)
                {
                    throw new ArgumentException("Animals shall not be created with empty name");
                }
                this._name = value;
            }
        }

        /// <summary>
        /// override ToString - it returns our string representation of an Animal.
        /// </summary>
        /// <returns>string representation of the Animal</returns>
        public override string ToString()
        {
            return this.stringRepresentation;
        }

    }
}
