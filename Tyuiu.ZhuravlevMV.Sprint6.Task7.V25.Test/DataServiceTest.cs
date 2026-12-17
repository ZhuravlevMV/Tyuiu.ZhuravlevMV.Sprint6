using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using Tyuiu.ZhuravlevMV.Sprint6.Task7.V25.Lib;

namespace Tyuiu.ZhuravlevMV.Sprint6.Task7.V25.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMatrix()
        {
            string path = Path.Combine(Path.GetTempPath(), "TestInPutFileTask7V25.csv");
            File.WriteAllLines(path, new string[]
            {
                "1;2;3;4;5;6;10;8",
                "1;2;3;4;5;6;7;8"
            });

            DataService ds = new DataService();
            int[,] res = ds.GetMatrix(path);

            int[,] wait = new int[,]
            {
                { 1, 2, 3, 4, 5, 6, 2, 8 },
                { 1, 2, 3, 4, 5, 6, 7, 8 }
            };

            CollectionAssert.AreEqual(wait, res);
            File.Delete(path);
        }
    }
}
