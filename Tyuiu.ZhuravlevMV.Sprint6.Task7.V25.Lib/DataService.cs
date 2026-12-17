using tyuiu.cources.programming.interfaces.Sprint6;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tyuiu.ZhuravlevMV.Sprint6.Task7.V25.Lib
{
    public class DataService : ISprint6Task7V25
    {
        public int[,] GetMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);
            lines = lines.Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();

            int rows = lines.Length;
            char sep = lines[0].Contains(";") ? ';' : ',';
            int columns = lines[0].Split(sep).Length;

            int[,] matrix = new int[rows, columns];

            for (int r = 0; r < rows; r++)
            {
                string[] values = lines[r].Split(sep);
                for (int c = 0; c < columns; c++)
                {
                    int val = Convert.ToInt32(values[c].Trim());
                    if (c == 6 && val % 5 == 0)
                    {
                        val = 2;
                    }
                    matrix[r, c] = val;
                }
            }

            return matrix;
        }
    }
}

