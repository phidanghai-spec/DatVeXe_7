using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using System;
using System.Threading;
using DatVeXe.Tests.Pages;
using DatVeXe.Tests.Helpers;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace DatVeXe.Tests
{
    /// <summary>
    /// Dual Session Tests - Kiểm tra sự đồng bộ dữ liệu giữa 2 tiến trình độc lập
    /// Yêu cầu: Admin tạo chuyến xe mới, User thấy ngay mà không bị lỗi session
    /// </summary>
    [TestClass]
    public class DualSessionBookingTests
    {
        private IWebDriver _adminDriver;
        private IWebDriver _userDriver;

        [TestInitialize]
        public void Setup()
        {
            // Thay vì chia đôi dễ bị mất hình, ta thiết lập cửa sổ to hẳn chồng lên nhau (Cascade)
            // Tạo User trước, Admin sau để Admin nằm trên cùng, đúng luồng Admin thao tác trước
            _userDriver = DriverFactory.CreateDriverAt(150, 50, 1100, 800);  
            _adminDriver = DriverFactory.CreateDriverAt(0, 0, 1100, 800); 
        }

        [TestCleanup]
        public void TearDown()
        {
            Thread.Sleep(3000);
            _adminDriver?.Quit();
            _adminDriver?.Dispose();
            _userDriver?.Quit();
            _userDriver?.Dispose();
        }

        [DataTestMethod]
        [DataRow("admin", "adminpassword", "duy", "12345678", "23:59", "2026-12-25", "45", "150000", "Trần Đăng Lưu", "0900230212", "luu@gmail.com")]
        [Description("Test sự đồng bộ: Admin tạo chuyến, User reload thấy ngay và đặt vé.")]
        public void DualSession_AdminTaoChuyenXe_UserTimVaDatVe(
            string adminUser, string adminPass, 
            string cusUser, string cusPass, 
            string inputGioKhoiHanh, string inputNgayDi, string inputSoGhe, string inputGia,
            string bookName, string bookPhone, string bookEmail)
        {
            var adminLogin = new LoginPage(_adminDriver);
            var userLogin = new LoginPage(_userDriver);

            // 1. Cả hai cùng đăng nhập theo Data truyền vào
            adminLogin.LoginAs(adminUser, adminPass);
            userLogin.LoginAs(cusUser, cusPass);

            // 2. Tab 2 (User) vào trang chủ đứng đợi
            _userDriver.Navigate().GoToUrl("http://localhost:5000/Home/Index");
            Thread.Sleep(2000);

            // 3. Tab 1 (Admin) vào trang tạo chuyến xe
            ((IJavaScriptExecutor)_adminDriver).ExecuteScript("window.focus();"); // Gọi Admin lên trước
            _adminDriver.Navigate().GoToUrl("http://localhost:5000/Admin/AddTrip");
            Thread.Sleep(2000);

            // Admin điền form chuyến xe (Dữ liệu chuẩn DatVeXe)
            // Cuộn trang xuống một chút để thầy cô nhìn rõ form
            ((IJavaScriptExecutor)_adminDriver).ExecuteScript("window.scrollBy(0, 300);");
            Thread.Sleep(1000);

            // Chọn dòng đầu tiên thay vì gán cứng giá trị phòng khi ID tuyến bị lệch
            var tuyenDropdown = new SelectElement(_adminDriver.FindElement(By.Id("MaTuyen")));
            tuyenDropdown.SelectByIndex(1); // Chọn option đầu tiên (bỏ qua "-- Chọn tuyến xe --")
            Thread.Sleep(1000);

            // Xử lý triệt để lỗi nhập Giờ (AM/PM) bằng JavaScript và ép Event để form nhận diện
            var thoiGianInput = _adminDriver.FindElement(By.Id("GioKhoiHanh"));
            ((IJavaScriptExecutor)_adminDriver).ExecuteScript($"arguments[0].value = '{inputGioKhoiHanh}'; arguments[0].dispatchEvent(new Event('change'));", thoiGianInput);
            Thread.Sleep(1000);

            // Input Ngày Đi không có ID, chỉ có Name
            var ngayDiInput = _adminDriver.FindElement(By.Name("NgayDi"));
            ((IJavaScriptExecutor)_adminDriver).ExecuteScript($"arguments[0].value = '{inputNgayDi}'; arguments[0].dispatchEvent(new Event('change'));", ngayDiInput);
            Thread.Sleep(1000);

            // Lăn thêm một chút để nhìn thấy nút Submit
            ((IJavaScriptExecutor)_adminDriver).ExecuteScript("window.scrollBy(0, 200);");
            
            var gheInput = _adminDriver.FindElement(By.Id("SoLuongGhe"));
            gheInput.Clear();
            gheInput.SendKeys(inputSoGhe); // Số ghế
            Thread.Sleep(1000);

            var giaInput = _adminDriver.FindElement(By.Id("Gia"));
            giaInput.Clear();
            giaInput.SendKeys(inputGia); // Giá vé
            Thread.Sleep(1000);

            // Admin: Click nút tạo
            var submitBtn = _adminDriver.FindElement(By.CssSelector("input[type='submit'], button[type='submit']"));
            ((IJavaScriptExecutor)_adminDriver).ExecuteScript("arguments[0].click();", submitBtn);
            Thread.Sleep(2000);
            
            // Xác nhận thêm thành công trên màn hình Admin
            Assert.IsTrue(_adminDriver.PageSource.Contains("Thêm chuyến xe thành công") || 
                          _adminDriver.PageSource.Contains("250.000") || 
                          _adminDriver.PageSource.Contains("250,000") || 
                          _adminDriver.PageSource.Contains(inputGia), "Admin tạo chuyến xe không thành công");

            // 4. Tab 2 (User) Reload lại trang
            ((IJavaScriptExecutor)_userDriver).ExecuteScript("window.focus();"); // Chuyển sang Tab User
            _userDriver.Navigate().Refresh();
            Thread.Sleep(3000); // Chờ rõ ràng để giáo viên xem

            // 5. Tab 2 (User) Tìm kiếm đúng chuyến xe Admin vừa tạo
            var searchNgayDi = _userDriver.FindElement(By.Name("ngayDi"));
            ((IJavaScriptExecutor)_userDriver).ExecuteScript($"arguments[0].value = '{inputNgayDi}'; arguments[0].dispatchEvent(new Event('change'));", searchNgayDi);
            Thread.Sleep(1000);

            var btnSearch = _userDriver.FindElement(By.CssSelector(".search-btn"));
            ((IJavaScriptExecutor)_userDriver).ExecuteScript("arguments[0].click();", btnSearch);
            Thread.Sleep(2000);

            // Xử lý chuỗi giá trị linh hoạt cho dấu chấm phẩy của C#
            string giaDot = string.Format("{0:N0}", double.Parse(inputGia)).Replace(",", ".");
            string giaComma = string.Format("{0:N0}", double.Parse(inputGia)).Replace(".", ",");

            // User phải nhìn thấy chuyến xe vừa được lọc ngay lập tức
            Assert.IsTrue(_userDriver.PageSource.Contains(giaDot) || 
                          _userDriver.PageSource.Contains(giaComma) || 
                          _userDriver.PageSource.Contains(inputGia), 
                $"User không thấy chuyến xe mới tạo ({inputGia}đ) của Admin sau khi Reload và Lọc");

            // Cửa sổ User đã được lọc, bấm đặt vé chuyến xe duy nhất hiển thị
            var routeCards = _userDriver.FindElements(By.CssSelector("a.route-card"));
            if(routeCards.Count > 0)
            {
                // Dùng JS Click để không bị chặn bởi Footer hay Banner
                ((IJavaScriptExecutor)_userDriver).ExecuteScript("arguments[0].click();", routeCards[0]);
                
                // Múi giờ an toàn cho trang Load
                var wait = new WebDriverWait(_userDriver, TimeSpan.FromSeconds(10));
                var tenInput = wait.Until(ExpectedConditions.ElementIsVisible(By.Name("BookingInfo.FullName")));

                // Cuộn trang xuống từ từ để thấy Form đặt vé
                ((IJavaScriptExecutor)_userDriver).ExecuteScript("window.scrollBy(0, 400);");
                Thread.Sleep(1000);

                var sdtInput = _userDriver.FindElement(By.Name("BookingInfo.PhoneNumber"));
                var mailInput = _userDriver.FindElement(By.Name("BookingInfo.Email"));

                IJavaScriptExecutor js = (IJavaScriptExecutor)_userDriver;
                js.ExecuteScript($"arguments[0].value = '{bookName}';", tenInput);
                js.ExecuteScript($"arguments[0].value = '{bookPhone}';", sdtInput);
                js.ExecuteScript($"arguments[0].value = '{bookEmail}';", mailInput);
                Thread.Sleep(2000); // Tạm dừng để thầy cô đọc được chữ vừa điền

                // Bấm chọn dãy ghế đầu tiên thông qua JS Click (tránh lỗi Intercept)
                var availableSeats = _userDriver.FindElements(By.CssSelector(".seat.available"));
                if(availableSeats.Count > 0) 
                {
                    js.ExecuteScript("arguments[0].click();", availableSeats[0]);
                }

                // Cuộn xuống tí nữa cho thấy nút Đặt Chỗ
                js.ExecuteScript("window.scrollBy(0, 300);");
                Thread.Sleep(1000);

                // Submit booking bằng JS Click
                var bookBtn = _userDriver.FindElement(By.Id("bookButton"));
                js.ExecuteScript("arguments[0].click();", bookBtn);
                Thread.Sleep(3000);

                // Trang FakeVNPay giả lập thanh toán
                if (_userDriver.Url.Contains("FakeVNPay"))
                {
                    var confirmBtn = _userDriver.FindElement(By.CssSelector("form[action*='FakeVNPayConfirm'] button[type='submit']"));
                    js.ExecuteScript("arguments[0].click();", confirmBtn);
                    Thread.Sleep(2000);
                }

                // Check trạng thái
                Assert.IsTrue(_userDriver.Url.Contains("MyBookings"), "Booking thất bại, không quay lại trang lịch sử");
            }
        }
    }
}
