using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace SeleniumTestRecords
{
    public class RecordsSeleniumTest
    {

        private static readonly string DriverDirectory = "C:\\WebDrivers";
        private static IWebDriver _driver;

        [ClassInitialize]
        public static void Setup()
        {
            _driver = new FirefoxDriver(DriverDirectory);
        }

        [ClassCleanup]
        public static void Teardown()
        {
            _driver.Dispose();
        }

        [Fact]
        public void TestMethod1()
        {
            //_driver.Navigate().GoToUrl("http://127.0.0.1:5500/Index.html");
            _driver.Navigate().GoToUrl("C:/Users/natug/Desktop/Code/3rd Semester/DrRecordsFrontEnd/Index.html");
            Xunit.Assert.Equal("Fisk", _driver.Title);
        }
    }
}
