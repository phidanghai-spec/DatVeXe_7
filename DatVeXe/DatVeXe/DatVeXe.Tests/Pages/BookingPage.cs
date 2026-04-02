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

        /// <summary>Vào thẳng trang đặt vé với mã chuyến cụ thể (dùng TestData.json)</summary>
        public void GoToTripBooking(string maChuyen)
        {
            _driver.Navigate().GoToUrl(_baseUrl + $"/Ticket/Book?maChuyen={maChuyen}");
            Thread.Sleep(1500);
        }

        /// <summary>Chọn ghế đầu tiên còn trống trong sơ đồ chỗ ngồi</summary>
        public bool SelectFirstAvailableSeat()
        {
            var seats = _driver.FindElements(By.CssSelector(".seat.available"));
            if (seats.Count == 0) return false;
            // Dùng JS click để chống lỗi ElementClickIntercepted
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", seats[0]);
            Thread.Sleep(800);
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
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", btn);
            Thread.Sleep(2000);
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
