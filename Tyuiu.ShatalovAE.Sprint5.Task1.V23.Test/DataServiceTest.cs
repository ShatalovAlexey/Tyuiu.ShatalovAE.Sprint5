using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.ShatalovAE.Sprint5.Task1.V23.Lib;

namespace Tyuiu.ShatalovAE.Sprint5.Task1.V23.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            DataService ds = new DataService();
            string path = ds.SaveToFileTextData(-5, 5);

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            Assert.AreEqual(true, fileExists);
        }
    }
}
