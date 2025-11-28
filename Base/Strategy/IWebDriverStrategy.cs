using OpenQA.Selenium;

namespace ARIDotNetCoreAutomationFrameWork.Base.Strategy
{
    /// <summary>
    /// This Interface provides strategy to open browserType based on user's choice of WebDriver
    /// </summary>
    internal interface IWebDriverStrategy
    {
        WebDriver OpenBrowser(string testName, BrowserType browserType);
    }
}
