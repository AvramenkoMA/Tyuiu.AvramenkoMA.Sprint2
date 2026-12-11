using Tyuiu.AvramenkoMA.Sprint2.Task0.V9.Lib;
namespace Tyuiu.AvramenkoMA.Sprint2.Task0.V9.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetCompareOperations()
        {
            DataService ds = new DataService();
            int x = 1054;
            int y = 375;
            bool[] res = ds.GetCompareOperations(x, y);
            bool[] wait = new bool[6] { true, true, true, true, true, false };

            CollectionAssert.AreEqual(wait, res);
        }
    }
}
