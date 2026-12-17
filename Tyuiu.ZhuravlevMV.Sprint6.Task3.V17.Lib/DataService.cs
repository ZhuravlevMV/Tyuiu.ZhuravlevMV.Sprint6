using tyuiu.cources.programming.interfaces.Sprint6;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tyuiu.ZhuravlevMV.Sprint6.Task3.V17.Lib
{
    public class DataService : ISprint6Task3V17
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetUpperBound(0) + 1;
            int columns = matrix.Length / rows;

            int[,] res = (int[,])matrix.Clone();

            int[] col4 = new int[rows];
            for (int i = 0; i < rows; i++)
            {
                col4[i] = res[i, 3];
            }

            Array.Sort(col4);

            for (int i = 0; i < rows; i++)
            {
                res[i, 3] = col4[i];
            }

            return res;
        }
    }
}

