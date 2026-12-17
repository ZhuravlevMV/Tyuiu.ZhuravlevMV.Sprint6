using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Tyuiu.ZhuravlevMV.Sprint6.Task1.V15.Lib;

namespace Tyuiu.ZhuravlevMV.Sprint6.Task1.V15.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();
            int startValue = -5;
            int stopValue = 5;
            int len = stopValue - startValue + 1;

            double[] valueWaitArray = new double[len];
            valueWaitArray[0] = -55.58;
            valueWaitArray[1] = -34.25;
            valueWaitArray[2] = 7.21;
            valueWaitArray[3] = 23.95;
            valueWaitArray[4] = 11.78;
            valueWaitArray[5] = 0.57;
            valueWaitArray[6] = -6.29;
            valueWaitArray[7] = -19.52;
            valueWaitArray[8] = -2.85;
            valueWaitArray[9] = 38.30;
            valueWaitArray[10] = 59.47;

            double[] res = ds.GetMassFunction(startValue, stopValue);
            CollectionAssert.AreEqual(valueWaitArray, res);
        }
    }
}
