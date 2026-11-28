using System;
using System.Globalization;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.ShatalovAE.Sprint5.Task5.V12.Lib
{
    public class DataService : ISprint5Task5V12
    {
        public double LoadFromDataFile(string path)
        {
            double sumPositive = 0;
            double sumNegative = 0;

            string content = File.ReadAllText(path);
            string[] tokens = content.Split(new char[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string token in tokens)
            {
                string normalized = token.Replace(',', '.');
                if (double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out double number))
                {
                    if (number % 1 == 0)
                    {
                        if (number > 0)
                        {
                            sumPositive += number;
                        }
                        else if (number < 0)
                        {
                            sumNegative += number;
                        }
                    }
                }
            }

            return Math.Round(sumPositive - sumNegative, 3);
        }
    }
}