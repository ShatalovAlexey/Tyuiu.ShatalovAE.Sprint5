using System;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.ShatalovAE.Sprint5.Task6.V6.Lib
{
    public class DataService : ISprint5Task6V6
    {
        public int LoadFromDataFile(string path)
        {
            string content = File.ReadAllText(path);
            int count = 0;
            foreach (char c in content)
            {
                if ((c >= 'а' && c <= 'я') || c == 'ё')
                {
                    count++;
                }
            }
            return count;
        }
    }
}
