using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyLib.FSM
{
    [Obsolete("NOT READY. JUST AN IDEA OF A UNIVERSAL FSM... TOO COMPLEX NOW :)")]
    public class FSM
    {
        private int _state = 0;
        public int State 
        {
            get
            {
                return this._state;
            }
            private set
            {
                this._state = value;
            }
        }

        public FSMConfig Config { get; private set; }
        public int EndState => this.Config.EndState;

        public FSM(FSMConfig config) 
        {
            this.Config = new FSMConfig(config);
        }
    }
}
