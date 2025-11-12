namespace MyLib
{
    /// <summary>
    /// Limited integer.
    /// You have a Int32 but you can limit it with min and max values.
    /// When you set a value out of range, the object produce an exeption.
    /// Give a MinValue or a MaxValue to limit it. Let one of them null, means
    /// we have no "limits".
    /// Limited Int descripts "inclusive" limitations.
    /// [a;b] ... exclusive ranges e.g. ]a;b] are not really supported. Put your limit accordingly!
    /// </summary>
    public class LimitedInt
    {
        private Int32 _value = 0;
        public Int32 Value 
        {
            get
            {
                return this._value;
            }
            set
            {
                var min = this.MinLimit;
                var max = this.MaxLimit;
                // test lower bound
                if (min != null && value < min) throw new ArgumentOutOfRangeException($"LimitedInt: value {value} is lower than allowed min {min}");
                // test upper bound
                if (max != null && value > max) throw new ArgumentOutOfRangeException($"LimitedInt: value {value} is higher than allowed max {max}");

                this._value = value;
            }
        }
        public Int32? MinLimit { get; set; } = null;
        public Int32? MaxLimit {  get; set; } = null;

        public LimitedInt(Int32? min, Int32? max) 
        {
            this.MinLimit = min;
            this.MaxLimit = max;
        }
        public LimitedInt(int value, Int32? min, Int32? max)
            :this(min,max)
        {
            this.Value = value;
        }
    }
}