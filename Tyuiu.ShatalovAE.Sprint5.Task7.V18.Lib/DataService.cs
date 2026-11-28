using System;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.ShatalovAE.Sprint5.Task7.V18.Lib
{
    public class DataService : ISprint5Task7V18
    {
        public string LoadDataAndSave(string path)
        {
            string content = File.ReadAllText(path);
            string result = content.Replace("н", "нн");

            string outPath = Path.Combine(Path.GetTempPath(), "OutPutFileTask7V18.txt");
            File.WriteAllText(outPath, result);
            return outPath;
        }
    }
}
