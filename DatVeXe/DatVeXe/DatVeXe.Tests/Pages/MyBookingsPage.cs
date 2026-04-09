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

            // Kéo nút bấm vào trung tâm màn hình để giáo viên thấy rõ ràng hành động
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({behavior: 'smooth', block: 'center'});", btnList[0]);
            Thread.Sleep(2000); // Cố tình delay 2s để thấy đang chuẩn bị click nút Hủy

            // Thực hiện Click bằng JavaScript để 100% xuyên qua các layer chặn (như Footer, Modal)
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", btnList[0]);
            Thread.Sleep(1000);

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

        /// <summary>Lấy nội dung thông báo thành công</summary>
        public string? GetSuccessMessage()
        {
            var alerts = _driver.FindElements(By.CssSelector(".alert-success"));
            return alerts.Count > 0 ? alerts[0].Text : null;
        }

        /// <summary>Lấy nội dung thông báo lỗi (ví dụ không cho hủy)</summary>
        public string? GetErrorMessage()
        {
            var alerts = _driver.FindElements(By.CssSelector(".alert-danger"));
            return alerts.Count > 0 ? alerts[0].Text : null;
        }
    }
}
