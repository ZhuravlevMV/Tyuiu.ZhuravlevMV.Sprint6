using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using Tyuiu.ZhuravlevMV.Sprint6.Task5.V17.Lib;

namespace Tyuiu.ZhuravlevMV.Sprint6.Task5.V17.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            string path = Path.Combine(Path.GetTempPath(), "TestInPutFileTask5V17.txt");
            File.WriteAllLines(path, new string[] { "12", "-5.4321", "0", "-10", "3.14", "-2.5" });

            DataService ds = new DataService();
            double[] res = ds.LoadFromDataFile(path);
            double[] wait = new double[] { -5.432, -10, -2.5 };

            CollectionAssert.AreEqual(wait, res);
            File.Delete(path);
        }
    }
}
