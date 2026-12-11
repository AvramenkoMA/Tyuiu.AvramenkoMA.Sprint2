using Tyuiu.AvramenkoMA.Sprint2.Task6.V9.Lib;

namespace Tyuiu.AvramenkoMA.Sprint2.Task6.V9.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidFindDateOfNextDay()
        {
            DataService ds = new DataService();

            Assert.AreEqual("02.09", ds.FindDateOfNextDay(9, 1));
            Assert.AreEqual("01.05", ds.FindDateOfNextDay(4, 30));
            Assert.AreEqual("01.03", ds.FindDateOfNextDay(2, 28));
        }
    }
}