using ARIDotNetCoreAutomationFrameWork.BrowserWrapper;
using ARIDotNetCoreAutomationFrameWork.Config;
using Newtonsoft.Json;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Remote;
using System;
using System.Collections.Generic;
using System.IO;

namespace ARIDotNetCoreAutomationFrameWork.Base.WebDriverWrapper
{
    /// <summary>
    /// Wrapper class for ChromeDriver
    /// </summary>
    internal class ChromeDriverWrapper : WebDriverWrapperBase
    {
        #region Private Fields

        private readonly string _chromeCapabilitiesFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "WebDriverCapabilities.json");

        #endregion

        #region Overridden Method

        internal override WebDriver GetWebDriver(string testName)
        {
            var chromeCapabilities = File.ReadAllText(_chromeCapabilitiesFilePath);
            var capabilities = JsonConvert.DeserializeObject<Dictionary<string, object>>(chromeCapabilities);
            var options = new ChromeOptionsWrapper(testName, capabilities);

            if (IsRemoteWebDriver)
            {
                return new RemoteWebDriver(new Uri(RemoteServerUri), options.GetAddedCapabilities(), TimeSpan.FromSeconds(Settings.Timeout));
            }

            // Local execution - no need for WebDriverManager anymore
            return new ChromeDriver(ChromeDriverService.CreateDefaultService(), (ChromeOptions)options.GetDriverOptions(), TimeSpan.FromSeconds(Settings.Timeout));
        }

        #endregion
    }
}
