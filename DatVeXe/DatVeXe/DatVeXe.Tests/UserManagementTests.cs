using Microsoft.VisualStudio.TestTools.UnitTesting;
using OfficeOpenXml;
using OpenQA.Selenium;
using System;
using System.IO;
using System.Threading;
using System.Linq;

namespace DatVeXe.Tests
{
    [TestClass]
    public class UserManagementTests : BaseTest
    {
        [TestMethod]
        [Description("Kiểm thử Quản lý Người Dùng: Thêm, Sửa, Xóa (đọc từ Excel)")]
        public void TC_User_Flow()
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
                
                try
                {
                    currentRow = GetExcelRow(worksheet, "TC_User_01");
                }
                catch
                {
                    Assert.Inconclusive("Không tìm thấy Test ID 'TC_User_01' trong Excel.");
                }

                string rawData = ReadTestData(worksheet, currentRow);
                var testData = ParseTestData(rawData);
                
                string fullname = testData.ContainsKey("fullname") ? testData["fullname"] : "User_Excel";
                string phone = testData.ContainsKey("phone") ? testData["phone"] : "0999888777";
                string email = testData.ContainsKey("email") ? testData["email"] : $"excel{Guid.NewGuid().ToString().Substring(0,5)}@gmail.com";
                string address = testData.ContainsKey("address") ? testData["address"] : "123 Excel Street";
                string username = testData.ContainsKey("username") ? testData["username"] : $"user_{Guid.NewGuid().ToString().Substring(0,5)}";
                
                string actualResult = "";

                try
                {
                    // 1. Thêm User (Đăng ký)
                    driver.Navigate().GoToUrl(baseUrl + "/Account/Register");
                    driver.FindElement(By.Id("FullName")).SendKeys(fullname);
                    driver.FindElement(By.Id("PhoneNumber")).SendKeys(phone);
                    driver.FindElement(By.Id("Email")).SendKeys(email);
                    driver.FindElement(By.Id("Address")).SendKeys(address);
                    driver.FindElement(By.Id("Username")).SendKeys(username);
                    driver.FindElement(By.Id("Password")).SendKeys("password123");

                    var regBtn = driver.FindElement(By.CssSelector("button.search-btn"));
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", regBtn);
                    Thread.Sleep(2000);
                    
                    // 2. Sửa thông tin
                    LoginAsUser(username, "password123");
                    driver.Navigate().GoToUrl(baseUrl + "/Customer/Edit");
                    Thread.Sleep(1000);

                    string updatedName = fullname + " Updated";
                    var nameInput = driver.FindElement(By.Id("FullName"));
                    nameInput.Clear();
                    nameInput.SendKeys(updatedName);

                    var saveBtn = driver.FindElement(By.CssSelector("button[type='submit'].action-button"));
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", saveBtn);
                    Thread.Sleep(2000);
                    
                    driver.Navigate().GoToUrl(baseUrl + "/Account/Logout");
                    Thread.Sleep(1000);

                    // 3. Admin kiểm tra và Xóa
                    LoginAsAdmin();
                    driver.Navigate().GoToUrl(baseUrl + "/AdminUser/Index");
                    Thread.Sleep(2000);

                    var tblRows = driver.FindElements(By.CssSelector("#userTable tbody tr.table-row"));
                    bool userFound = false;

                    foreach (var row in tblRows)
                    {
                        if (row.Text.Contains(username))
                        {
                            userFound = true;
                            // Kiểm tra đã edit tên chưa
                            if (!row.Text.Contains(updatedName))
                            {
                                throw new Exception("Tên user chưa được update hiển thị.");
                            }
                            
                            // Tiến hành xóa
                            var deleteBtn = row.FindElement(By.CssSelector(".btn-delete"));
                            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", deleteBtn);
                            driver.SwitchTo().Alert().Accept();
                            Thread.Sleep(2000);
                            break;
                        }
                    }

                    if (!userFound) throw new Exception("Không tìm thấy user vừa tạo trên trang quản lý Admin.");
                    
                    try { ScrollToElement(driver.FindElement(By.Id("userTable"))); } catch {}
                    TakeScreenshot("User_Success_Proof", currentRow);

                    // PASS
                    actualResult = "Flow Thêm -> Sửa -> Xóa hoàn tất thành công.";
                    worksheet.Cells[currentRow, 7].Value = actualResult;
                    worksheet.Cells[currentRow, 8].Value = "Pass";
                }
                catch (Exception ex)
                {
                    actualResult = "Lỗi: " + ex.Message;
                    worksheet.Cells[currentRow, 7].Value = actualResult;
                    worksheet.Cells[currentRow, 8].Value = "Fail";
                    Assert.Fail(actualResult);
                }
                finally
                {
                    worksheet.Cells[currentRow, 9].Value = GetAllScreenshotLinks();
                    package.Save();
                }
            }
        }
    }
}
