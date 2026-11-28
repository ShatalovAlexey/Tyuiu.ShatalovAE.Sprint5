using System;
using System.Globalization;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.ShatalovAE.Sprint5.Task4.V7.Lib
{
    public class DataService : ISprint5Task4V7
    {
        public double LoadFromDataFile(string path)
        {
            string content = File.ReadAllText(path).Trim().Replace(',', '.');
            double x = Convert.ToDouble(content, CultureInfo.InvariantCulture);
            double y = (1.0 / Math.Cos(x)) + Math.Pow(x, 3);
            return Math.Round(y, 3);
        }
    }
}
