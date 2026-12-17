using tyuiu.cources.programming.interfaces.Sprint6;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tyuiu.ZhuravlevMV.Sprint6.Task5.V17.Lib
{
    public class DataService : ISprint6Task5V17
    {
        public int len = 0;

        public double[] LoadFromDataFile(string path)
        {
            List<double> nums = new List<double>();

            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    double val = Convert.ToDouble(line.Trim().Replace(',', '.'), CultureInfo.InvariantCulture);
                    val = Math.Round(val, 3);

                    if (val < 0)
                    {
                        nums.Add(val);
                    }
                }
            }

            len = nums.Count;
            return nums.ToArray();
        }
    }
}

