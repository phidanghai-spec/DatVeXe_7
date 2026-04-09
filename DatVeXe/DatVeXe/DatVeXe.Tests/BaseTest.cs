using Microsoft.VisualStudio.TestTools.UnitTesting;
using OfficeOpenXml;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;

namespace DatVeXe.Tests
{
    [TestClass]
    public class BaseTest
    {
        protected IWebDriver driver = null!;
        protected WebDriverWait wait = null!;
        protected string baseUrl = "http://localhost:5000";

        // Tự động tìm đường dẫn thư mục gốc của project test (nơi chứa file .csproj)
        protected static readonly string ProjectDir = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;
        
        // Theo như trên whiteboard, file excel tên là NhomD01_TCs.xlsx
        protected static readonly string ExcelFileName = "NhomD01_TCs.xlsx";
        protected static readonly string OriginalFilePath = Path.Combine(ProjectDir, ExcelFileName);
        
        // Vị trí lưu screenshot
        protected static readonly string ScreenshotDir = Path.Combine(ProjectDir, "TestResults", "Screenshots");
        protected List<string> _screenshots = new List<string>();

        [TestInitialize]
        public void Setup()
        {
            ExcelPackage.License.SetNonCommercialPersonal("Student Project");
            
            var options = new ChromeOptions();
            options.AddArgument("--incognito"); // Tránh lưu cache/mật khẩu
            // options.AddArgument("headless"); // Chạy ẩn

            driver = new ChromeDriver(options);
            driver.Manage().Window.Size = new System.Drawing.Size(1200, 800);
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(3);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        [TestCleanup]
        public void Teardown()
        {
            Thread.Sleep(2000); // Tạm dừng để dễ quan sát kết quả
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
            }
        }

        // ============================================================
        // EXCEL DATA READING HELPERS (Theo mã nguồn tham khảo)
        // ============================================================

        /// <summary>
        /// Tìm row number trong Excel dựa vào Test ID (cột 2 - B).
        /// VD: GetExcelRow(ws, "TC_Users_01") → 3
        /// </summary>
        protected int GetExcelRow(ExcelWorksheet worksheet, string testId)
        {
            if (worksheet.Dimension == null) return -1;
            
            for (int row = 1; row <= worksheet.Dimension.End.Row; row++)
            {
                var cellValue = worksheet.Cells[row, 2].Value?.ToString()?.Trim();
                if (cellValue != null && cellValue.Equals(testId, StringComparison.OrdinalIgnoreCase))
                {
                    return row;
                }
            }
            throw new Exception($"Không tìm thấy Test ID '{testId}' trong cột B (2) của Excel.");
        }

        /// <summary>
        /// Đọc raw data test từ cột 6 (F) tại hàng excelRow.
        /// </summary>
        protected string ReadTestData(ExcelWorksheet worksheet, int excelRow)
        {
            var value = worksheet.Cells[excelRow, 5].Value;
            return value?.ToString() ?? "";
        }

        /// <summary>
        /// Parse raw data test string thành Dictionary.
        /// Hỗ trợ format: Key: Value (Ví dụ: Email: test@gmail.com)
        /// </summary>
        protected Dictionary<string, string> ParseTestData(string rawData)
        {
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrWhiteSpace(rawData)) return result;

            var lines = rawData.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var rawLine in lines)
            {
                var line = rawLine.Trim().TrimStart('-').Trim();
                if (string.IsNullOrWhiteSpace(line)) continue;

                // Pattern: "Key: Value"
                var kvMatch = Regex.Match(line, @"^(\w[\w\s]*?)\s*:\s*(.+)$");
                if (kvMatch.Success)
                {
                    string key = kvMatch.Groups[1].Value.Trim().ToLower().Replace(" ", "");
                    string val = kvMatch.Groups[2].Value.Trim();
                    result[key] = val;
                }
            }
            return result;
        }

        // ============================================================
        // SELENIUM HELPERS
        // ============================================================

        protected void LoginAsAdmin()
        {
            driver.Navigate().GoToUrl(baseUrl + "/Account/Login");
            Thread.Sleep(1000);

            driver.FindElement(By.Id("Username")).SendKeys("admin");
            driver.FindElement(By.Id("Password")).SendKeys("adminpassword");
            
            var btnLogin = driver.FindElement(By.CssSelector("button[type='submit']"));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", btnLogin);
            Thread.Sleep(2000);
        }

        protected void LoginAsUser(string username, string password)
        {
            driver.Navigate().GoToUrl(baseUrl + "/Account/Login");
            Thread.Sleep(1000);

            driver.FindElement(By.Id("Username")).SendKeys(username);
            driver.FindElement(By.Id("Password")).SendKeys(password);

            var btnLogin = driver.FindElement(By.CssSelector("button[type='submit']"));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", btnLogin);
            Thread.Sleep(2000);
        }

        protected string TakeScreenshot(string testName, int row)
        {
             return TakeScreenshot(driver, testName, row);
        }

        protected string TakeScreenshot(IWebDriver customDriver, string testName, int row)
        {
            if (!Directory.Exists(ScreenshotDir))
                Directory.CreateDirectory(ScreenshotDir);

            var screenshot = ((ITakesScreenshot)customDriver).GetScreenshot();
            string filename = $"R{row}_{testName}_{DateTime.Now:HHmmss}.png";
            string fullPath = Path.Combine(ScreenshotDir, filename);
            screenshot.SaveAsFile(fullPath);

            _screenshots.Add(filename);
            return filename;
        }

        /// <summary>
        /// Cuộn tới element và căn vào giữa màn hình
        /// </summary>
        protected void ScrollToElement(IWebElement element)
        {
            ScrollToElement(driver, element);
        }

        protected void ScrollToElement(IWebDriver targetDriver, IWebElement element)
        {
            try {
                ((IJavaScriptExecutor)targetDriver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", element);
                Thread.Sleep(500);
            } catch {}
        }

        protected void ScrollToTop()
        {
             ((IJavaScriptExecutor)driver).ExecuteScript("window.scrollTo(0, 0);");
             Thread.Sleep(500);
        }

        protected string GetAllScreenshotLinks()
        {
            return string.Join("\n", _screenshots);
        }
    }
}
