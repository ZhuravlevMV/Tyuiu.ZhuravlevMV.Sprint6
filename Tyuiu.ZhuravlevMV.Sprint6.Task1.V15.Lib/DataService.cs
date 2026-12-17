using tyuiu.cources.programming.interfaces.Sprint6;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tyuiu.ZhuravlevMV.Sprint6.Task1.V15.Lib
{
    public class DataService : ISprint6Task1V15
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = (stopValue - startValue) + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double y;
                if (Math.Abs(x - 0.7) < 0.0001)
                {
                    y = 0;
                }
                else
                {
                    y = Math.Cos(x) / (x - 0.7) - Math.Sin(x) * 12 * x + 2;
                    y = Math.Round(y, 2);
                }
                valueArray[count] = y;
                count++;
            }

            return valueArray;
        }
    }
}

