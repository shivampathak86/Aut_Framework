using AventStack.ExtentReports;
using AventStack.ExtentReports.Model;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Remote;

namespace ARIDotNetCoreAutomationFrameWork.Base
{
    /// <summary>
    /// Base settings to be used in entire execution cycle
    /// </summary>
    public class ParallelConfig
    {
        public WebDriver Driver { get; set; }
        public BasePage CurrentPage { get; set; }
        public Actions Action { get; set; }

        /// <summary>
        /// Take screenshot for ExtentReports report
        /// </summary>
        /// <param name="Name">Title of screenshot</param>
        /// <returns>MediaEntityModelProvider</returns>
        public Media CaptureScreenshotAndReturnModel(string Name)
        {
            var screenshot = ((ITakesScreenshot)Driver).GetScreenshot().AsBase64EncodedString;

            return MediaEntityBuilder.CreateScreenCaptureFromBase64String(screenshot, Name).Build();
        }

    }
}
