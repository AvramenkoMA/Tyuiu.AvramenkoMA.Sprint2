using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.AvramenkoMA.Sprint2.Task2.V23.Lib
{
    public class DataService : ISprint2Task2V23
    {
        public bool CheckDotInShadedArea(int x, int y)
        {
            bool res;

            if (((x >= 3) && (x <= 5) && (y >= 3) && (y <= 5)) ||
                ((x >= 9) && (x <= 12) && (y >= 3) && (y <= 12)) ||
                ((x >= 6) && (x <= 8) && (y >= 6) && (y <= 12)) ||
                ((x == 13) && (y >= 6) && (y <= 8)) ||
                ((y == 11) && (x >= 3) && (x <= 13)))
            {
                res = true;
            }
            else
            {
                res = false;
            }

            return res;
        }
    }
}
