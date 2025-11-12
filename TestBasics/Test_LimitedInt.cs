
using MyLib;

namespace TestBasics
{
    [TestClass]
    public sealed class Test_LimitedInt
    {
        private LimitedInt? _dut = null;
        
        [TestInitialize]
        /// Initialize for EVERY single test we design
        public void InitTest()
        {
            this._dut = new LimitedInt(50,-100,100);
        }

        [TestCleanup]
        /// Cleanup for EVERY single test we design
        public void Cleanup()
        {
            this._dut = null;
        }

        private void checkValues(int value=0, int? min = null, int? max=null)
        {
            Assert.AreEqual(value, this._dut!.Value);
            Assert.AreEqual(min,this._dut.MinLimit);
            Assert.AreEqual(max,this._dut.MaxLimit);
        }

        [TestMethod]
        [Description("Test overload constructor with range settings. (null,null)")]
        public void Test_00_Construct_01()
        {
            this._dut = new LimitedInt(null, null);
            // default we have a 0 value and no min and max range limits.
            this.checkValues(0, null, null);

            // we set a very low value and expect - it is just set.
            var value = int.MinValue;
            this._dut.Value = value;
            this.checkValues(value, null, null);

            // we set a very high value and expect - it is just set.
            value = int.MaxValue;
            this._dut.Value = value;
            this.checkValues(value, null, null);
        }

        [TestMethod]
        [Description("Test overload constructor with range settings. (-10,null)")]
        public void Test_00_Construct_02()
        {
            this._dut = new LimitedInt(-10, null);
            this.checkValues(0, -10, null);

            // we set a very high value and expect - it is just set.
            var value = int.MaxValue;
            this._dut.Value = value;
            this.checkValues(value, -10, null);

            // we set the min limit to it -> works...
            value = this._dut.MinLimit.GetValueOrDefault(-10);
            this._dut.Value = value;
            this.checkValues(value, -10, null);

            // we set a value just one below the limit -> we expect an exception!
            value = value - 1;
            Assert.ThrowsException<ArgumentOutOfRangeException>(()=>this._dut.Value = value);

        }

        [TestMethod]
        [Description("Test overload constructor with range settings. (null,10)")]
        public void Test_00_Construct_03()
        {
            this._dut = new LimitedInt(null, 10);
            this.checkValues(0, null, 10);

            // we set a very low value and expect - it is just set.
            var value = int.MinValue;
            this._dut.Value = value;
            this.checkValues(value, null, 10);

            // we set the max limit to it -> works...
            value = this._dut.MaxLimit.GetValueOrDefault(10);
            this._dut.Value = value;
            this.checkValues(value, null, 10);

            // we set a value just one above the limit -> we expect an exception!
            value = value + 1;
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => this._dut.Value = value);
        }

        [TestMethod]
        [Description("Test overload constructor with range settings. (-10,10)")]
        public void Test_00_Construct_04()
        {
            this._dut = new LimitedInt(-10, 10);
            this.checkValues(0, -10, 10);

            // we set min and max limits -> works
            var value = this._dut.MinLimit.GetValueOrDefault(-10);
            this._dut.Value = value;
            this.checkValues(value, -10, 10);
            value = this._dut.MaxLimit.GetValueOrDefault(10);
            this._dut.Value = value;
            this.checkValues(value, -10, 10);

            // we set out of range values -> expect an exception...
            value = this._dut.MinLimit.GetValueOrDefault(-11) - 1;
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => this._dut.Value = value);
            value = this._dut.MaxLimit.GetValueOrDefault(11) + 1;
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => this._dut.Value = value);
        }

        [TestMethod]
        [Description("Test overload constructor with max range settings. (-max,max)")]
        public void Test_00_Construct_05()
        {
            var min = int.MinValue;
            var max = int.MaxValue;
            this._dut = new LimitedInt(min, max);
            this.checkValues(0, min, max);

            // we set min and max limits -> works
            var value = this._dut.MinLimit.GetValueOrDefault(min);
            this._dut.Value = value;
            this.checkValues(value, min, max);
            value = this._dut.MaxLimit.GetValueOrDefault(max);
            this._dut.Value = value;
            this.checkValues(value, min, max);

            // min and max limits are within int32 range.
            // if you set a value just above or below, the int32 "rolls over" without us really
            // be able to detect... we COULD put e.g. a max value into, increment, and check
            // for the max-min integer, and the test then just "WARNS"
        }
        [TestMethod]
        [Description("Test overload constructor with default DUT creation.")]
        public void Test_00_Construct_06()
        {
            this.checkValues(50, -100, 100);
            Assert.ThrowsException<ArgumentOutOfRangeException>(()=>this._dut!.Value=int.MinValue);
            Assert.ThrowsException<ArgumentOutOfRangeException>(()=>this._dut!.Value=101);

            // just a normal usage.
            this._dut!.Value = 10;
            this.checkValues(10, -100, 100);
        }


    }
}
