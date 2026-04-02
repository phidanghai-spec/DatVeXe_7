using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System.Threading;

namespace DatVeXe.Tests.Pages
{
    /// <summary>
    /// Page Object Model – Trang Admin: Quản lý đơn đặt vé và thống kê
    /// </summary>
    public class AdminDashboardPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;
        private readonly string _baseUrl;

        public AdminDashboardPage(IWebDriver driver, string baseUrl = "http://localhost:5000")
        {
            _driver = driver;
            _wait = new WebDriverWait(driver, System.TimeSpan.FromSeconds(10));
            _baseUrl = baseUrl;
        }

        /// <summary>Vào trang Quản lý đặt vé (DatVe/Index)</summary>
        public void GoToOrderManagement()
        {
            _driver.Navigate().GoToUrl(_baseUrl + "/DatVe/Index");
            Thread.Sleep(1500);
        }

        /// <summary>Vào trang Thống kê</summary>
        public void GoToStats()
        {
            _driver.Navigate().GoToUrl(_baseUrl + "/ThongKe/Index");
            Thread.Sleep(1500);
        }

        /// <summary>Đếm số đơn đặt vé trong bảng quản lý</summary>
        public int GetOrderCount()
        {
            var rows = _driver.FindElements(By.CssSelector("table tbody tr"));
            return rows.Count;
        }

        /// <summary>Đếm số vé trong trang DatVe/Index (bảng danh sách vé)</summary>
        public int GetTicketCount()
        {
            GoToOrderManagement();
            Thread.Sleep(1000);
            var rows = _driver.FindElements(By.CssSelector("table tbody tr"));
            return rows.Count;
        }

        /// <summary>Reload trang và lấy số đơn mới nhất (dùng cho Parallel Test)</summary>
        public int RefreshAndGetOrderCount()
        {
            _driver.Navigate().Refresh();
            Thread.Sleep(2000);
            return GetOrderCount();
        }

        /// <summary>Kiểm tra trang Thống kê có hiển thị card báo cáo không</summary>
        public bool IsStatsPageVisible()
        {
            var cards = _driver.FindElements(By.CssSelector(".card-title"));
            return cards.Count > 0;
        }

        /// <summary>Vào trang Quản lý chuyến xe (Admin/TripManagement)</summary>
        public void GoToTripManagement()
        {
            _driver.Navigate().GoToUrl(_baseUrl + "/Admin/TripManagement");
            Thread.Sleep(1500);
        }
    }
}
