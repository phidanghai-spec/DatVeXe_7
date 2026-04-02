using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;

namespace DatVeXe.Tests.Helpers
{
    /// <summary>
    /// Factory để tạo ChromeDriver với cấu hình chuẩn.
    /// Mọi test đều dùng hàm này thay vì tự new ChromeDriver()
    /// để đảm bảo cấu hình nhất quán (Maximize, Timeout, v.v.)
    /// </summary>
    public static class DriverFactory
    {
        /// <summary>
        /// Tạo một ChromeDriver mới với cấu hình chuẩn:
        /// - Maximize window (phóng to toàn màn hình)
        /// - ImplicitWait 2 giây
        /// </summary>
        public static IWebDriver CreateDriver(bool headless = false)
        {
            var options = new ChromeOptions();
            options.AddArgument("--incognito");

            if (headless)
            {
                // Dùng cho CI/CD – chạy ẩn không cần màn hình
                options.AddArgument("--headless=new");
                options.AddArgument("--no-sandbox");
                options.AddArgument("--disable-dev-shm-usage");
            }

            // Ngăn thông báo "Chrome is being controlled by automated software"
            options.AddExcludedArgument("enable-automation");
            options.AddAdditionalOption("useAutomationExtension", false);

            var driver = new ChromeDriver(options);

            // BẮT BUỘC: Phóng to màn hình (theo yêu cầu của giáo viên)
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(2);

            return driver;
        }

        /// <summary>
        /// Tạo một ChromeDriver mới với cửa sổ ở vị trí cụ thể.
        /// Dùng cho Parallel Test để hiển thị 2 cửa sổ cạnh nhau.
        /// </summary>
        public static IWebDriver CreateDriverAt(int x, int y, int width = 1200, int height = 800)
        {
            var options = new ChromeOptions();
            options.AddArgument("--incognito"); // Tắt cảnh báo password
            options.AddExcludedArgument("enable-automation");
            options.AddAdditionalOption("useAutomationExtension", false);

            var driver = new ChromeDriver(options);
            driver.Manage().Window.Size = new System.Drawing.Size(width, height);
            driver.Manage().Window.Position = new System.Drawing.Point(x, y);
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5); // Tăng implicit wait

            return driver;
        }
    }
}
