using Microsoft.VisualStudio.TestTools.UnitTesting;
using OfficeOpenXml;
using OpenQA.Selenium;
using System;
using System.IO;
using System.Threading;

namespace DatVeXe.Tests
{
    [TestClass]
    public class RouteManagementTests : BaseTest
    {
        [TestMethod]
        [Description("Kiểm thử Quản lý Tuyến Đường: Thêm, Sửa, Xóa (đọc từ Excel)")]
        public void TC_Route_Flow()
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
                    currentRow = GetExcelRow(worksheet, "TC_Route_01");
                }
                catch
                {
                    Assert.Inconclusive("Không tìm thấy Test ID 'TC_Route_01' trong Excel.");
                }

                string rawData = ReadTestData(worksheet, currentRow);
                var testData = ParseTestData(rawData);
                
                string diemDau = testData.ContainsKey("diemdau") ? testData["diemdau"] : "Hà Nội";
                string diemCuoi = testData.ContainsKey("diemcuoi") ? testData["diemcuoi"] : "Sapa";
                string diemCuoiUpdate = diemCuoi + " (Cập nhật)";
                string actualResult = "";

                try
                {
                    LoginAsAdmin();
                    driver.Navigate().GoToUrl(baseUrl + "/TuyenXe/Create");
                    Thread.Sleep(1000);

                    driver.FindElement(By.Id("DiemDi")).SendKeys(diemDau);
                    driver.FindElement(By.Id("DiemDen")).SendKeys(diemCuoi);
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", driver.FindElement(By.CssSelector("input[type='submit'], button[type='submit']")));
                    Thread.Sleep(2000);

                    driver.Navigate().GoToUrl(baseUrl + "/TuyenXe/Index");
                    Thread.Sleep(1500);
                    var tableRows = driver.FindElements(By.CssSelector("table tbody tr"));
                    IWebElement targetRow = null;
                    foreach(var row in tableRows) if (row.Text.Contains(diemCuoi)) { targetRow = row; break; }

                    if (targetRow == null) throw new Exception("Không tìm thấy Tuyến xe vừa tạo.");

                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", targetRow.FindElement(By.XPath(".//a[contains(@href, 'Edit')]")));
                    Thread.Sleep(1500);
                    var inputCuoi = driver.FindElement(By.Id("DiemDen"));
                    inputCuoi.Clear();
                    inputCuoi.SendKeys(diemCuoiUpdate);
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", driver.FindElement(By.CssSelector("input[type='submit'], button[type='submit']")));
                    Thread.Sleep(2000);

                    driver.Navigate().GoToUrl(baseUrl + "/TuyenXe/Index");
                    Thread.Sleep(1500);
                    var updatedRows = driver.FindElements(By.CssSelector("table tbody tr"));
                    IWebElement rowToDelete = null;
                    foreach(var row in updatedRows) if (row.Text.Contains(diemCuoiUpdate)) { rowToDelete = row; break; }

                    if (rowToDelete != null)
                    {
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", rowToDelete.FindElement(By.XPath(".//a[contains(@href, 'Delete')]")));
                        Thread.Sleep(1500);
                        try { driver.SwitchTo().Alert().Accept(); Thread.Sleep(2000); } catch {
                            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", driver.FindElement(By.CssSelector("input[type='submit'], button[type='submit']")));
                            Thread.Sleep(2000);
                        }
                    }

                    if(driver.FindElements(By.TagName("table")).Count > 0) ScrollToElement(driver.FindElement(By.TagName("table")));
                    TakeScreenshot("Route_Success_Proof", currentRow);

                    actualResult = $"Flow Thêm ({diemDau}-{diemCuoi}), Sửa, Xóa Tuyến Đường hoàn tất.";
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
