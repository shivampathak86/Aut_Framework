using ARIDotNetCoreAutomationFrameWork.Base.WebDriverWrapper;
using OpenQA.Selenium;
using OpenQA.Selenium.Remote;
using System.Collections.Generic;

namespace ARIDotNetCoreAutomationFrameWork.Base.Factory
{
    /// <summary>
    /// Factory class providing access to desired WebDriver wrapper object
    /// </summary>
    internal class WebDriverWrapperFactory
    {
        internal static WebDriver CreateWebDriver(string testName, BrowserType browserType)
        {
            var webDrivers = new Dictionary<BrowserType, WebDriverWrapperBase>()
            {
                {BrowserType.Chrome, new ChromeDriverWrapper()},
                {BrowserType.Firefox, new FirefoxDriverWrapper()}
            };

            if(webDrivers.ContainsKey(browserType) )
            {
                return webDrivers[browserType].GetWebDriver(testName);
            }
            return null;
        }
    }
}
