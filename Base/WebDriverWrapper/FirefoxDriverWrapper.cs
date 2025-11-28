using ARIDotNetCoreAutomationFrameWork.BrowserWrapper;
using ARIDotNetCoreAutomationFrameWork.Config;
using Newtonsoft.Json;
using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Remote;
using System;
using System.Collections.Generic;
using System.IO;

namespace ARIDotNetCoreAutomationFrameWork.Base.WebDriverWrapper
{
    /// <summary>
    /// Wrapper class for FirefoxDriver
    /// </summary>
    internal class FirefoxDriverWrapper : WebDriverWrapperBase
    {
        #region Private Fields

        private readonly string _firefoxCapabilitiesFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "WebDriverCapabilities.json");

        #endregion

        #region Overridden Method

        internal override WebDriver GetWebDriver(string testName)
        {
            var firefoxCapabilities = File.ReadAllText(_firefoxCapabilitiesFilePath);
            var capabilities = JsonConvert.DeserializeObject<Dictionary<string, object>>(firefoxCapabilities);
            var options = new FirefoxOptionsWrapper(testName, capabilities);

            if (IsRemoteWebDriver)
            {
                return new RemoteWebDriver(
                    new Uri(RemoteServerUri),
                    options.GetAddedCapabilities(),
                    TimeSpan.FromSeconds(Settings.Timeout)
                );
            }

            // Local execution - no need to setup driver manually anymore
            return new FirefoxDriver(
                FirefoxDriverService.CreateDefaultService(),
                (FirefoxOptions)options.GetDriverOptions(),
                TimeSpan.FromSeconds(Settings.Timeout)
            );
        }

        #endregion
    }
}
