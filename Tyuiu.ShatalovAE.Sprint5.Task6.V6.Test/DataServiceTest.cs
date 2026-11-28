using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.ShatalovAE.Sprint5.Task6.V6.Lib;

namespace Tyuiu.ShatalovAE.Sprint5.Task6.V6.Test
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
                File.WriteAllText(path, "Привет, World! Ёжик");
                int res = ds.LoadFromDataFile(path);
                Assert.AreEqual(8, res);
            }
            finally
            {
                if (File.Exists(path)) File.Delete(path);
            }
        }
    }
}
