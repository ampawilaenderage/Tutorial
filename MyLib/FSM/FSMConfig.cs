namespace MyLib.FSM
{
    [Obsolete("NOT READY. JUST AN IDEA OF A UNIVERSAL FSM... TOO COMPLEX NOW :)")]
    public class FSMConfig
    {
        /// <summary>
        /// default constructor
        /// </summary>
        public FSMConfig()
        {
        }

        // Copy constructor.
        public FSMConfig(FSMConfig other)
        {
            this.EndState = other.EndState;
        }

        public int EndState { get; set; } = 0;
    }
}