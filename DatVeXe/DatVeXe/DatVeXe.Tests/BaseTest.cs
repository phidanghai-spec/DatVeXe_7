using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace DatVeXe.Tests
{
    [TestClass]
    public class BaseTest
    {
        protected IWebDriver driver;
        protected WebDriverWait wait;
        protected string baseUrl = "http://localhost:5000"; // Chỉnh sửa port ứng với IIS Express của project DatVeXe

        [TestInitialize]
        public void Setup()
        {
            // Thiết lập Chrome Options (ẩn cửa sổ hoặc bật incognito nếu cần)
            // Đã cài đặt NuGet Selenium.WebDriver.ChromeDriver nội bộ nên chạy Chrome là an toàn và KHÔNG vướng SeleniumManager
            var options = new ChromeOptions();
            options.AddArgument("--incognito"); // Tắt cảnh báo lộ mật khẩu của Google Password Manager
            // Để chạy ẩn (CI/CD) có thể bật: options.AddArgument("headless");

            driver = new ChromeDriver(options);
            // driver.Manage().Window.Maximize(); // Tắt maximize theo yêu cầu
            driver.Manage().Window.Size = new System.Drawing.Size(1200, 800); // Đặt kích thước cố định vừa màn hình
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(2);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10)); // Tăng timeout cho ổn định
        }

        [TestCleanup]
        public void Teardown()
        {
            // Tạm dừng 3 giây để người xem từ từ tận hưởng quá trình trước khi tắt tự động
            System.Threading.Thread.Sleep(3000);
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
            }
        }
    }
}
