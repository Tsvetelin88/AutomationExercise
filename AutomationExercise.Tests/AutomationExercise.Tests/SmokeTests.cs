using NUnit.Framework;
using AutomationExercise.Tests.Drivers;
using AutomationExercise.Tests.Pages;

namespace AutomationExercise.Tests
{
    [TestFixture]
    public class SmokeTests : DriverFactory
    {
        private HomePage homePage;

        [SetUp]
        public void SetUp()
        {
            InitDriver();
            homePage = new HomePage(Driver);
        }

        [Test]
        public void HomePageShouldLoad()
        {
            homePage.Open();

            Assert.That(homePage.GetTitle(), Does.Contain("Automation"));
            Assert.That(homePage.IsPageLoaded(), Is.True);
        }

        [TearDown]
        public void TearDown()
        {
            QuitDriver();
        }
    }
}
