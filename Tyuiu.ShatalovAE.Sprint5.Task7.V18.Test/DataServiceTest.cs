using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.ShatalovAE.Sprint5.Task7.V18.Lib;

namespace Tyuiu.ShatalovAE.Sprint5.Task7.V18.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadDataAndSave()
        {
            DataService ds = new DataService();
            string path = Path.GetTempFileName();
            try
            {
                File.WriteAllText(path, "окно и сон");
                string outPath = ds.LoadDataAndSave(path);
                Assert.AreEqual(true, File.Exists(outPath));
                Assert.AreEqual("окнно и сонн", File.ReadAllText(outPath));
            }
            finally
            {
                if (File.Exists(path)) File.Delete(path);
            }
        }
    }
}
