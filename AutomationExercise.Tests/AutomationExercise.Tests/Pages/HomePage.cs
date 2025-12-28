using OpenQA.Selenium;

namespace AutomationExercise.Tests.Pages
{
    public class HomePage : BasePage
    {
        private readonly string Url = "https://automationexercise.com";

        public HomePage(IWebDriver driver) : base(driver)
        {
        }

        // Locators
        private By Logo => By.Id("header");

        // Actions
        public void Open()
        {
            Driver.Navigate().GoToUrl(Url);
        }

        public string GetTitle()
        {
            return Driver.Title;
        }

        public bool IsPageLoaded()
        {
            return WaitForElement(Logo).Displayed;
        }
    }
}
