using tyuiu.cources.programming.interfaces.Sprint6;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tyuiu.ZhuravlevMV.Sprint6.Task6.V4.Lib
{
    public class DataService : ISprint6Task6V4
    {
        public string CollectTextFromFile(string path)
        {
            string resStr = "";
            string text = File.ReadAllText(path);
            string[] words = text.Split(new char[] { ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string word in words)
            {
                if (word.Contains("n"))
                {
                    resStr += word + " ";
                }
            }

            return resStr.Trim();
        }
    }
}

