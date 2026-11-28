using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.ShatalovAE.Sprint5.Task4.V7.Lib;

namespace Tyuiu.ShatalovAE.Sprint5.Task4.V7.Test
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
                File.WriteAllText(path, "0");
                double res = ds.LoadFromDataFile(path);
                Assert.AreEqual(1, res);
            }
            finally
            {
                if (File.Exists(path)) File.Delete(path);
            }
        }
    }
}
