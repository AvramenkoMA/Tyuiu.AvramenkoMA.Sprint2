using Tyuiu.AvramenkoMA.Sprint2.Task5.V11.Lib;

namespace Tyuiu.AvramenkoMA.Sprint2.Task5.V11.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidFindDateOfNextDay()
        {
            DataService ds = new DataService();

            Assert.AreEqual("02.09.2023", ds.FindDateOfNextDay(2023, 9, 1));
            Assert.AreEqual("01.03.2023", ds.FindDateOfNextDay(2023, 2, 28));
            Assert.AreEqual("01.01.2024", ds.FindDateOfNextDay(2023, 12, 31));
        }
    }
}
