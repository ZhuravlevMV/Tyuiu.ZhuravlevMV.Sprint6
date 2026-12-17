using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using Tyuiu.ZhuravlevMV.Sprint6.Task6.V4.Lib;

namespace Tyuiu.ZhuravlevMV.Sprint6.Task6.V4.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCollectTextFromFile()
        {
            string path = Path.Combine(Path.GetTempPath(), "TestInPutFileTask6V4.txt");
            File.WriteAllText(path, "hello sun world green sky open");

            DataService ds = new DataService();
            string res = ds.CollectTextFromFile(path);
            string wait = "sun green open";

            Assert.AreEqual(wait, res);
            File.Delete(path);
        }
    }
}
