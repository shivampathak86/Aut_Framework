using ARIDotNetCoreAutomationFrameWork.Base.Factory;
using OpenQA.Selenium;

namespace ARIDotNetCoreAutomationFrameWork.Base.Strategy
{
    /// <summary>
    /// This class provides test specific strategy for opening WebDriver based on user's choice. This strategy has ability to accept 
    /// dyanamic WebDriver capabilities from test(test project) through Json file and set those capabilities in the choosen of WebDriver. 
    /// Currently this strategy supports Chrome and Firefox
    /// </summary>
    internal class TestSpecificWebDriverStrategy : IWebDriverStrategy
    {
         WebDriver IWebDriverStrategy.OpenBrowser(string testName, BrowserType browserType)
        {
           return WebDriverWrapperFactory.CreateWebDriver(testName, browserType);
        }
    }
}
