using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System.Threading;

namespace DatVeXe.Tests.Pages
{
    /// <summary>
    /// Page Object Model – Trang Lịch Sử Đặt Vé của Khách Hàng
    /// </summary>
    public class MyBookingsPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;
        private readonly string _baseUrl;

        public MyBookingsPage(IWebDriver driver, string baseUrl = "http://localhost:5000")
        {
            _driver = driver;
            _wait = new WebDriverWait(driver, System.TimeSpan.FromSeconds(10));
            _baseUrl = baseUrl;
        }

        public void GoTo()
        {
            _driver.Navigate().GoToUrl(_baseUrl + "/Customer/MyBookings");
            Thread.Sleep(1500);
        }

        /// <summary>Đếm số vé đang hiển thị trên trang lịch sử</summary>
        public int GetBookingCount()
        {
            var cards = _driver.FindElements(By.CssSelector(".ticket-card"));
            return cards.Count;
        }

        /// <summary>Kiểm tra trang có hiển thị tiêu đề "Lịch sử đặt vé" không</summary>
        public bool IsPageVisible()
        {
            var header = _driver.FindElements(By.CssSelector(".bookings-header h2"));
            return header.Count > 0;
        }

        /// <summary>Bấm Hủy vé đầu tiên trong danh sách và xác nhận Alert</summary>
        public bool CancelFirstBooking()
        {
            var btnList = _driver.FindElements(By.CssSelector("form[action*='CancelBooking'] button"));
            if (btnList.Count == 0) return false;

            btnList[0].Click();
            Thread.Sleep(800);

            // Xác nhận Confirm Alert
            try
            {
                _wait.Until(ExpectedConditions.AlertIsPresent());
                _driver.SwitchTo().Alert().Accept();
                Thread.Sleep(2500);
                return true;
            }
            catch { return false; }
        }

        /// <summary>Kiểm tra thông báo Success sau khi hủy vé</summary>
        public bool HasSuccessMessage()
        {
            var alerts = _driver.FindElements(By.CssSelector(".alert-success"));
            return alerts.Count > 0;
        }
    }
}
