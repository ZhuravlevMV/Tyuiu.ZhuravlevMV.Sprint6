using tyuiu.cources.programming.interfaces.Sprint6;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tyuiu.ZhuravlevMV.Sprint6.Task4.V26.Lib
{
    public class DataService : ISprint6Task4V26
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = (stopValue - startValue) + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double y;
                if (Math.Abs(2 * x - 0.5) < 0.0001)
                {
                    y = 0;
                }
                else
                {
                    y = 5 - 3 * x + (1 + Math.Sin(x)) / (2 * x - 0.5);
                    y = Math.Round(y, 2);
                }
                valueArray[count] = y;
                count++;
            }

            return valueArray;
        }
    }
}

