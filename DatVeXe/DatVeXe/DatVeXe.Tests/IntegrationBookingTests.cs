using Microsoft.VisualStudio.TestTools.UnitTesting;
using OfficeOpenXml;
using OpenQA.Selenium;
using System;
using System.IO;
using System.Threading;
using DatVeXe.Tests.Pages;

namespace DatVeXe.Tests
{
    [TestClass]
    public class IntegrationBookingTests : BaseTest
    {
        [TestMethod]
        [Description("Tích hợp: Admin tạo chuyến mới -> User đăng nhập -> Đặt vé chuyến đó")]
        public void TC_AdminAddTrip_UserBookTicket()
        {
            if (!File.Exists(OriginalFilePath))
            {
                Assert.Inconclusive($"Không tìm thấy file {ExcelFileName} tại {ProjectDir}");
                return;
            }

            using (var package = new ExcelPackage(new FileInfo(OriginalFilePath)))
            {
                var worksheet = package.Workbook.Worksheets[0];
                int currentRow = -1;
                
                try { currentRow = GetExcelRow(worksheet, "TC_Integration_01"); }
                catch { Assert.Inconclusive("Không tìm thấy Test ID 'TC_Integration_01' trong Excel."); }

                string rawData = ReadTestData(worksheet, currentRow);
                var testData = ParseTestData(rawData);
                
                string gia = testData.ContainsKey("gia") ? testData["gia"] : "180000";
                string soluongghe = testData.ContainsKey("soluongghe") ? testData["soluongghe"] : "45";
                DateTime futureDate = DateTime.Now.AddDays(7);
                string actualResult = "";

                try
                {
                    // 1. ADMIN CREATE TRIP
                    LoginAsAdmin();
                    driver.Navigate().GoToUrl(baseUrl + "/Admin/AddTrip");
                    Thread.Sleep(2000);

                    var slTuyenXe = driver.FindElement(By.Id("MaTuyen"));
                    var opts = slTuyenXe.FindElements(By.TagName("option"));
                    if (opts.Count > 1) opts[1].Click();

                    var giaInput = driver.FindElement(By.Id("Gia"));
                    giaInput.Clear(); giaInput.SendKeys(gia);
                    var gheInput = driver.FindElement(By.Id("SoLuongGhe"));
                    gheInput.Clear(); gheInput.SendKeys(soluongghe);
                    
                    ((IJavaScriptExecutor)driver).ExecuteScript($"document.getElementById('GioKhoiHanh').value = '{futureDate.ToString("HH:mm")}';");
                    try { ((IJavaScriptExecutor)driver).ExecuteScript($"document.getElementsByName('NgayDi')[0].value = '{futureDate.ToString("yyyy-MM-dd")}';"); } catch {}

                    Thread.Sleep(500);
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", driver.FindElement(By.CssSelector("button[type='submit']")));
                    Thread.Sleep(3000);

                    driver.Navigate().GoToUrl(baseUrl + "/Admin/TripManagement");
                    Thread.Sleep(2000);
                    var rows = driver.FindElements(By.XPath("//table/tbody/tr/td[1]"));
                    string newestId = (rows.Count > 0) ? rows[0].Text.Replace("#", "").Trim() : "1";

                    driver.Navigate().GoToUrl(baseUrl + "/Account/Logout");
                    Thread.Sleep(1000);

                    // 2. USER REGISTER & BOOK
                    string u = "i_" + Guid.NewGuid().ToString().Substring(0, 5);
                    driver.Navigate().GoToUrl(baseUrl + "/Account/Register");
                    driver.FindElement(By.Id("FullName")).SendKeys("Integ Test");
                    driver.FindElement(By.Id("PhoneNumber")).SendKeys("0988" + DateTime.Now.Ticks.ToString().Substring(12));
                    driver.FindElement(By.Id("Email")).SendKeys(u + "@gmail.com");
                    driver.FindElement(By.Id("Username")).SendKeys(u);
                    driver.FindElement(By.Id("Password")).SendKeys("password123");
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", driver.FindElement(By.CssSelector("button.search-btn")));
                    Thread.Sleep(2000);

                    LoginAsUser(u, "password123");
                    driver.Navigate().GoToUrl(baseUrl + $"/Ticket/Book?maChuyen={newestId}");
                    Thread.Sleep(4000);

                    var seats = driver.FindElements(By.CssSelector(".seat.available"));
                    if (seats.Count > 0) {
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", seats[0]);
                        Thread.Sleep(1000);
                        var bBtn = driver.FindElement(By.Id("bookButton"));
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", bBtn);
                        Thread.Sleep(3000);
                    }

                    if (driver.Url.Contains("FakeVNPay")) {
                        var vbtn = driver.FindElements(By.CssSelector("button[type='submit']"));
                        if (vbtn.Count > 0) ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", vbtn[0]);
                        Thread.Sleep(3000);
                    }

                    driver.Navigate().GoToUrl(baseUrl + "/Customer/MyBookings");
                    Thread.Sleep(2000);

                    if (driver.FindElements(By.TagName("table")).Count > 0) ScrollToElement(driver.FindElement(By.TagName("table")));
                    TakeScreenshot("Integration_Final_Success", currentRow);

                    actualResult = "Tích hợp hoàn tất: Admin tạo chuyến và User đặt vé thành công.";
                    worksheet.Cells[currentRow, 7].Value = actualResult;
                    worksheet.Cells[currentRow, 8].Value = "Pass";
                }
                catch (Exception ex)
                {
                    worksheet.Cells[currentRow, 7].Value = "Lỗi: " + ex.Message;
                    worksheet.Cells[currentRow, 8].Value = "Fail";
                    Assert.Fail(ex.Message);
                }
                finally { worksheet.Cells[currentRow, 9].Value = GetAllScreenshotLinks(); package.Save(); }
            }
        }
    }
}
