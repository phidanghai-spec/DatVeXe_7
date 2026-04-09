using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System.Collections.Generic;
using System.Threading;

namespace DatVeXe.Tests.Pages
{
    /// <summary>
    /// Page Object Model – Trang Đặt Vé (Chọn ghế + Điền Form)
    /// </summary>
    public class BookingPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;
        private readonly string _baseUrl;

        public BookingPage(IWebDriver driver, string baseUrl = "http://localhost:5000")
        {
            _driver = driver;
            _wait = new WebDriverWait(driver, System.TimeSpan.FromSeconds(10));
            _baseUrl = baseUrl;
        }

        /// <summary>Vào trang chủ và click vào chuyến xe đầu tiên có sẵn</summary>
        public bool SelectFirstAvailableTrip()
        {
            _driver.Navigate().GoToUrl(_baseUrl + "/Home/Index");
            Thread.Sleep(1500);

            var routes = _driver.FindElements(By.CssSelector(".route-card"));
            if (routes.Count == 0) return false;

            routes[0].Click();
            Thread.Sleep(1500);
            return true;
        }

        /// <summary>Vào thẳng trang đặt vé với mã chuyến cụ thể hoặc tự tìm chuyến mới nhất nếu rỗng</summary>
        public void GoToTripBooking(string maChuyen)
        {
            if (maChuyen == "CHU01") // Tìm chuyến có ghế
            {
                _driver.Navigate().GoToUrl(_baseUrl + "/Home/Index"); // Customer ko có quyền vào Admin
                Thread.Sleep(1500);
                
                var routeLinks = _driver.FindElements(By.CssSelector(".route-card"));
                System.Collections.Generic.List<string> ids = new System.Collections.Generic.List<string>();
                foreach(var r in routeLinks) {
                    string href = r.GetAttribute("href");
                    if (string.IsNullOrEmpty(href)) continue;
                    int idx = href.IndexOf("maChuyen=", System.StringComparison.OrdinalIgnoreCase);
                    if (idx > -1) {
                        string val = href.Substring(idx + 9);
                        int ampIdx = val.IndexOf('&');
                        if (ampIdx > -1) val = val.Substring(0, ampIdx);
                        ids.Add(val);
                    }
                }
                
                string foundId = "CHU01";
                foreach(var id in ids) {
                    _driver.Navigate().GoToUrl(_baseUrl + $"/Ticket/Book?maChuyen={id}");
                    Thread.Sleep(1000);
                    var seats = _driver.FindElements(By.CssSelector(".seat.available"));
                    if (seats.Count > 0) {
                        return; // Found a trip with seats, we are already on the page!
                    }
                }
                throw new System.Exception("Không tìm thấy chức năng đặt vé hoặc không có ghế trống trên toàn chuyến xe!");
            }
            _driver.Navigate().GoToUrl(_baseUrl + $"/Ticket/Book?maChuyen={maChuyen}");
            Thread.Sleep(2000);
        }

        /// <summary>Chọn ghế đầu tiên còn trống trong sơ đồ chỗ ngồi</summary>
        public bool SelectFirstAvailableSeat()
        {
            var seats = _driver.FindElements(By.CssSelector(".seat.available"));
            if (seats.Count == 0) return false;
            // Dùng JS click để chống lỗi ElementClickIntercepted
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView(true);", seats[0]);
            Thread.Sleep(500);
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", seats[0]);
            Thread.Sleep(1000); // Làm chậm lại cho giáo viên nhìn thấy ghế đã chọn
            return true;
        }

        /// <summary>Điền thông tin khách hàng vào form booking</summary>
        public void FillCustomerInfo(string fullName, string phone, string email)
        {
            var tenInput = _wait.Until(ExpectedConditions.ElementExists(By.Name("BookingInfo.FullName")));
            var sdtInput = _driver.FindElement(By.Name("BookingInfo.PhoneNumber"));
            var mailInput = _driver.FindElement(By.Name("BookingInfo.Email"));

            // Dùng JavaScript để ghi đè dữ liệu phòng trường hợp input bị gắn thuộc tính readonly
            IJavaScriptExecutor js = (IJavaScriptExecutor)_driver;
            js.ExecuteScript("arguments[0].value = arguments[1];", tenInput, fullName);
            Thread.Sleep(400);

            js.ExecuteScript("arguments[0].value = arguments[1];", sdtInput, phone);
            Thread.Sleep(400);

            js.ExecuteScript("arguments[0].value = arguments[1];", mailInput, email);
            Thread.Sleep(600);
        }

        /// <summary>Bấm Xác nhận đặt vé và chuyển sang trang thanh toán</summary>
        public void SubmitBooking()
        {
            var btn = _driver.FindElement(By.Id("bookButton"));
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView(true);", btn);
            Thread.Sleep(1000); // Làm chậm nút xác nhận thanh toán
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", btn);
            Thread.Sleep(3000); // Chờ load VNPay
        }

        /// <summary>Xác nhận thanh toán FakeVNPay (bấm nút "Đã thanh toán")</summary>
        public void ConfirmFakePayment()
        {
            // Trang FakeVNPay có form POST với nút submit
            var btnConfirm = _wait.Until(ExpectedConditions.ElementExists(
                By.CssSelector("form[action*='FakeVNPayConfirm'] button[type='submit'], button.confirm-payment, input[type='submit']")));
            Thread.Sleep(1000); // Để cô giáo nhìn thấy màn hình QR
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", btnConfirm);
            Thread.Sleep(3000); // Chờ server xử lý lưu database
        }

        public bool IsOnFakeVNPayPage()
        {
            return _driver.Url.Contains("FakeVNPay");
        }

        public string GetPageTitle()
        {
            return _driver.Title;
        }
    }
}
