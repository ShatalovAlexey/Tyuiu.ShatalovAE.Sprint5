using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.ShatalovAE.Sprint5.Task5.V12.Lib;

namespace Tyuiu.ShatalovAE.Sprint5.Task5.V12.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();
            string path = Path.GetTempFileName();
            try
            {
                File.WriteAllText(path, "10 -4 2.5 -6 5");
                double res = ds.LoadFromDataFile(path);
                Assert.AreEqual(25, res);
            }
            finally
            {
                if (File.Exists(path)) File.Delete(path);
            }
        }
    }
}
