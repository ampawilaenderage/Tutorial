namespace Store
{
    /// <summary>
    /// Warez! :) (the rest you know!)
    /// </summary>
    public class Ware
    {
        /// <summary>
        /// constructor overloaded (with parameter)
        /// </summary>
        /// <param name="name"></param>
        /// <param name="price"></param>
        /// <param name="rabatt"></param>
        public Ware (string name, float price, float? rabatt = null)
        {
            this.Name = name;
            this.SetPreisIncRabatt(price, rabatt);
        }

        /// <summary>
        /// Ware name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Price backing field
        /// </summary>
        private float _price = 0f;
        
        // get the price
        public float GetPrice(bool inclRabatt = true)
        {
            float result = this._price;
            if (inclRabatt)
            {
                result = result * this.Rabatt;
            }
            return Math.Abs(result);
        }

        /// <summary>
        /// Set the new price...
        /// </summary>
        /// <param name="value">The new price</param>
        /// <param name="newRabatt">If wanted also a new rabatt - default null - means dont change rabatt.</param>
        public void SetPreisIncRabatt(float value, float? newRabatt = null)
        {
            this._price = Math.Abs(value);
            
            if (newRabatt != null)
            {
                this.Rabatt = Math.Abs(newRabatt ?? 1f);
            }
        }

        /// <summary>
        /// print ware to console
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        internal void Print()
        {
            Console.WriteLine($"Ware '{this.Name}': {this.GetPrice():F2} Eur. incl. Rabatt (Rabatt-Faktor: {this.Rabatt})");
        }

        /// <summary>
        /// Rabatt of the ware.
        /// </summary>
        public float Rabatt { get; private set; } = 1.0f;
    }
}