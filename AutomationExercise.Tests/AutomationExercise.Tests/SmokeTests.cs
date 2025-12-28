using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;

[TestFixture]
public class SmokeTests
{
    [Test]
    public void HomePageShouldLoad()
    {
        new DriverManager().SetUpDriver(new ChromeConfig());

        IWebDriver driver = new ChromeDriver();
        driver.Navigate().GoToUrl("https://automationexercise.com");

        Assert.That(driver.Title, Does.Contain("Automation"));

        driver.Quit();
    }
}