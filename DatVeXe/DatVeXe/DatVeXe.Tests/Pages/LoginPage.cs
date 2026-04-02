using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System.Threading;

namespace DatVeXe.Tests.Pages
{
    /// <summary>
    /// Page Object Model – Trang Đăng nhập
    /// Dùng chung cho cả Admin và Customer bằng cách truyền username/password khác nhau
    /// </summary>
    public class LoginPage
    {
        protected readonly IWebDriver _driver;
        protected readonly WebDriverWait _wait;
        protected readonly string _baseUrl;

        public LoginPage(IWebDriver driver, string baseUrl = "http://localhost:5000")
        {
            _driver = driver;
            _baseUrl = baseUrl;
            _wait = new WebDriverWait(driver, System.TimeSpan.FromSeconds(10));
        }

        public void GoTo()
        {
            _driver.Navigate().GoToUrl(_baseUrl + "/Account/Login");
            Thread.Sleep(800);
        }

        public void LoginAs(string username, string password)
        {
            GoTo();
            _wait.Until(ExpectedConditions.ElementIsVisible(By.Id("Username"))).Clear();
            _driver.FindElement(By.Id("Username")).SendKeys(username);
            Thread.Sleep(400);
            _driver.FindElement(By.Id("Password")).Clear();
            _driver.FindElement(By.Id("Password")).SendKeys(password);
            Thread.Sleep(400);
            _driver.FindElement(By.CssSelector("button.search-btn")).Click();
            Thread.Sleep(2500); // Chờ Server xử lý Login + Cookie
        }

        public bool IsLoggedIn()
        {
            // Kiểm tra nếu URL không còn ở /Login là đăng nhập thành công
            return !_driver.Url.Contains("/Account/Login");
        }

        public bool HasErrorMessage()
        {
            var errors = _driver.FindElements(By.CssSelector(".alert-danger, .text-danger"));
            return errors.Count > 0;
        }
    }
}
