using Microsoft.VisualStudio.TestTools.UnitTesting;
using OfficeOpenXml;
using OpenQA.Selenium;
using System;
using System.IO;
using System.Threading;

namespace DatVeXe.Tests
{
    [TestClass]
    public class TripManagementTests : BaseTest
    {
        [TestMethod]
        [Description("Kiểm thử Quản lý Chuyến Xe: Thêm, Sửa, Xóa (đọc từ Excel)")]
        public void TC_Trip_Flow()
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
                    currentRow = GetExcelRow(worksheet, "TC_Trip_01");
                }
                catch
                {
                    Assert.Inconclusive("Không tìm thấy Test ID 'TC_Trip_01' trong Excel.");
                }

                string rawData = ReadTestData(worksheet, currentRow);
                var testData = ParseTestData(rawData);
                
                string gia = testData.ContainsKey("gia") ? testData["gia"] : "150000";
                string soluongghe = testData.ContainsKey("soluongghe") ? testData["soluongghe"] : "40";
                string giokhoihanh = testData.ContainsKey("giokhoihanh") ? testData["giokhoihanh"] : DateTime.Now.AddDays(1).ToString("yyyy-MM-ddTHH:mm");
                string idTuyenXe = testData.ContainsKey("idtuyenxe") ? testData["idtuyenxe"] : "1";
                string giaUpdate = testData.ContainsKey("giaupdate") ? testData["giaupdate"] : "200000";

                string actualResult = "";

                try
                {
                    LoginAsAdmin();
                    driver.Navigate().GoToUrl(baseUrl + "/Admin/TripManagement");
                    Thread.Sleep(1500);
                    System.Collections.Generic.List<string> beforeIds = new System.Collections.Generic.List<string>();
                    var beforeRows = driver.FindElements(By.XPath("//table/tbody/tr/td[1]"));
                    foreach(var row in beforeRows) beforeIds.Add(row.Text.Trim());

                    // 1. Thêm Chuyến Xe
                    driver.Navigate().GoToUrl(baseUrl + "/Admin/AddTrip");
                    Thread.Sleep(1000);

                    var slTuyenXe = driver.FindElement(By.Id("MaTuyen"));
                    var options = slTuyenXe.FindElements(By.TagName("option"));
                    if (options.Count > 1) options[options.Count - 1].Click();

                    driver.FindElement(By.Id("Gia")).SendKeys(gia);
                    driver.FindElement(By.Id("SoLuongGhe")).SendKeys(soluongghe);
                    
                    var inputGio = driver.FindElement(By.Id("GioKhoiHanh"));
                    ((IJavaScriptExecutor)driver).ExecuteScript($"arguments[0].value = '{giokhoihanh.Substring(11, 5)}';", inputGio);

                    try {
                        var inputNgay = driver.FindElement(By.Name("NgayDi"));
                        ((IJavaScriptExecutor)driver).ExecuteScript($"arguments[0].value = '{giokhoihanh.Substring(0, 10)}';", inputNgay);
                    } catch {}

                    var btnAdd = driver.FindElement(By.CssSelector("button[type='submit']"));
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", btnAdd);
                    Thread.Sleep(2000);

                    // 2. Sửa Chuyến Xe
                    driver.Navigate().GoToUrl(baseUrl + "/Admin/TripManagement");
                    Thread.Sleep(1500);
                    var afterRows = driver.FindElements(By.XPath("//table/tbody/tr/td[1]"));
                    string targetId = "";
                    foreach (var row in afterRows)
                    {
                        string id = row.Text.Trim();
                        if (!beforeIds.Contains(id)) { targetId = id.Replace("#", "").Trim(); break; }
                    }

                    var btnEdit = driver.FindElement(By.CssSelector($"a[href*='EditTrip/{targetId}']"));
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", btnEdit);
                    Thread.Sleep(1500);

                    var inputGia = driver.FindElement(By.Id("Gia"));
                    inputGia.Clear();
                    inputGia.SendKeys(giaUpdate);
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", driver.FindElement(By.CssSelector("button[type='submit']")));
                    Thread.Sleep(2000);

                    // 3. Xóa
                    driver.Navigate().GoToUrl(baseUrl + "/Admin/TripManagement");
                    Thread.Sleep(1500);
                    var btnDelete = driver.FindElement(By.XPath($"//table/tbody/tr[td[contains(.,'{targetId}')]]//button[contains(@class,'btn-delete')]"));
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", btnDelete);
                    driver.SwitchTo().Alert().Accept();
                    Thread.Sleep(2000);

                    if (driver.FindElements(By.TagName("table")).Count > 0) ScrollToElement(driver.FindElement(By.TagName("table")));
                    TakeScreenshot("Trip_Success_Proof", currentRow);

                    actualResult = $"Flow Thêm, Sửa, Xóa chuyến #{targetId} thành công.";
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
