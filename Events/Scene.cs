
using System.ComponentModel;

namespace Events
{
    class PropAccessEventArgs<T> : CancelEventArgs
    {
        public PropAccessEventArgs(T value, T newValue, bool read = false, bool write = false, bool cancel = false)
        {
            this.Value = value;
            this.NewValue = newValue;
            this.ReadAccess = read;
            this.WriteAccess = write;
            this.Cancel = cancel;
        }
        public T Value { get; set; }
        public T NewValue { get; set; }
        public bool ReadAccess { get; private set; } = false;
        public bool WriteAccess { get; private set; } = false;

        public override string ToString() => $"Value: {this.Value}, NewValue={this.NewValue}, Read:{this.ReadAccess}, Write:{this.WriteAccess}, Cancel:{this.Cancel}";
    }

    internal class Scene
    {
        public event EventHandler<PropAccessEventArgs<int>> OnGetValue;
        public event EventHandler<PropAccessEventArgs<int>> OnBeforeSetValue;
        public event EventHandler<PropAccessEventArgs<int>> OnAfterSetValue;

        private int _value = 0;
        public int Value
        {
            get
            { 
                var handler = this.OnGetValue;
                if (handler != null)
                {
                    var args = new PropAccessEventArgs<int>(value: this._value, newValue: this._value, read: true);
                    handler(this, args);
                }
                return this._value;
            }
            set 
            {
                // on before set -> fire event onbefore set...(it is cancel-able!)
                var args = new PropAccessEventArgs<int>(value: this._value, newValue: value, write: true);
                var beforeHandler = this.OnBeforeSetValue;
                if (beforeHandler != null)
                {
                    beforeHandler(this, args); // <<< FIRE! >>>
                }

                // did callback cancel? we see that in the hander-args (it is by REF!!!)
                if (!args.Cancel)
                {
                    this._value = value;
                    var afterHandler = this.OnAfterSetValue;
                    args.Value = value;
                    if (afterHandler != null)
                    {
                        afterHandler(this, args);
                    }
                }
                else
                {
                    Console.WriteLine("VALUE PROP SET CANCELED!");
                }

            }
        }

        public Scene()
        {
        }

        internal void Run()
        {
            // check a read value callback...
            var trash = this.Value;

            // two times we set the value, one time you able to cancel if you want...
            this.Value = 100;
            Console.WriteLine($"DEBUG: scene nach setzen 100: value = {this._value}");

            this.Value = 200;
            Console.WriteLine($"DEBUG: scene nach setzen 200: value = {this._value}");
        }
    }
}