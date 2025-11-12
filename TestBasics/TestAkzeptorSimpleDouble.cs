using MyLib.Extensions;

namespace TestBasics;

[TestClass]
public class TestAkzeptorSimpleDouble
{
    private bool error = false;
    private bool akzepted = false;

    private void check(bool e, bool a)
    {
        Assert.AreEqual(e, this.error);
        Assert.AreEqual(a, this.akzepted);
    }
    private void test(string s, bool expectedError, bool expectedAkzepted, bool akzeptDouble=true)
    {
        s.SimpleParseDoubleString(out this.error, out this.akzepted, akzeptDouble);
        this.check(expectedError, expectedAkzepted);
    }

    [TestMethod]
    public void Test_EmptyString()
    {
        this.test("", false, false);
    }
    [TestMethod]
    public void Test_SimpleDigits()
    {
        this.test("1", false, true);
        this.test("123", false, true);
    }
    [TestMethod]
    public void Test_SignedDigits()
    {
        this.test("+1", false, true);
        this.test("-1", false, true);
        this.test("+123", false, true);
        this.test("-123", false, true);
    }
    [TestMethod]
    public void Test_InvalidSignProblem()
    {
        this.test("++1343434.28", true, false);
        this.test("--12383.98", true, false);
    }
    [TestMethod]
    public void Test_InvalidInputs()
    {
        this.test("0xFFAB", true, false);
        this.test("ABC", true, false);

    }
    [TestMethod]
    public void Test_NonDoubleMode()
    {
        var mode = false;
        this.test("1234", false, true, mode);
        this.test("+1234", false, true, mode);
        this.test("1234.4", true, false, mode);
        this.test("-1234", false, true, mode);
        this.test("x21348", true, false, mode);
        this.test("++23", true, false, mode);
        this.test("--23", true, false, mode);
    }
}
