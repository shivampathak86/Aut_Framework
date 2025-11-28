using ARIDotNetCoreAutomationFrameWork.BrowserOptionsWrapper;
using ARIDotNetCoreAutomationFrameWork.Config;
using Newtonsoft.Json;
using OpenQA.Selenium;
using OpenQA.Selenium.BiDi;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ARIDotNetCoreAutomationFrameWork.BrowserWrapper
{
    /// <summary>
    ///  Wrapper class for ChromeOptions to accept capabilities provided from test and set in ChromeOptions class
    /// </summary>
    internal class ChromeOptionsWrapper : DriverOptionsWrapperBase
    {
        #region Ctor

        internal ChromeOptionsWrapper(string testName, Dictionary<string, object> chromeCapabilities) : base(testName, chromeCapabilities)
        {
            ChromeOptions = new ChromeOptions();
            BuildOptions();
        }

        #endregion

        #region Internal

        internal ChromeOptions ChromeOptions { get; }

        #endregion

        #region Overidden Methods

        protected internal override ICapabilities GetAddedCapabilities()
        {

            return ChromeOptions.ToCapabilities();
        }

        protected internal override DriverOptions GetDriverOptions()
        {
            return ChromeOptions;
        }

        #endregion

        #region Build Chrome Capabilities
        private void BuildOptions()
        {
            try
            {
                AddDefaultCapablities();
                foreach (var chromeCapability in BrowserCapabilities)
                {
                    if (string.IsNullOrEmpty(chromeCapability.Key))
                    {
                        continue;
                    }
                    if (chromeCapability.Key.Equals(Arguments))
                    {
                        AddArguments(chromeCapability);
                        continue;

                    }
                    if (chromeCapability.Key.Equals(Extensions))
                    {
                        AddExtensions(chromeCapability);
                        continue;

                    }
                    if (chromeCapability.Key.Equals(Preferences))
                    {
                        AddPreferences(chromeCapability);
                        continue;

                    }
                    if (chromeCapability.Key.Equals(SelenoidOptions) || chromeCapability.Key.Equals(MoonOptions))
                    {
                        AddCloudOptions(chromeCapability);
                        continue;
                    }
                    if (chromeCapability.Key.Equals(GlobalCapability))
                    {
                        AddGlobalCapability(chromeCapability);
                        continue;
                    }
                    if (chromeCapability.Key.Equals(PageloadStrategy))
                    {
                        AddPageLoadStragegy(chromeCapability);
                        continue;
                    }
                    else
                    {
                        ChromeOptions.AddAdditionalChromeOption(chromeCapability.Key, chromeCapability.Value);
                        continue;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Adding Chrome Capabilities
        private void AddExtensions(KeyValuePair<string, object> chromeCapability)
        {
            try
            {
                var extensions = JsonConvert.DeserializeObject<string[]>(chromeCapability.Value.ToString());
                foreach (var extension in extensions)
                {
                    ChromeOptions.AddExtension(extension);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void AddGlobalCapability(KeyValuePair<string, object> chromeCapability)
        {
            try
            {
                var capablities = JsonConvert.DeserializeObject<Dictionary<string, object>>(chromeCapability.Value.ToString());
                foreach (var capability in capablities)
                {
                    ChromeOptions.AddAdditionalOption(capability.Key, capability.Value);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void AddPreferences(KeyValuePair<string, object> chromeCapability)
        {
            try
            {
                var prefs = JsonConvert.DeserializeObject<Dictionary<string, object>>(chromeCapability.Value.ToString());
                foreach (var userPreference in prefs)
                {

                    ChromeOptions.AddUserProfilePreference(userPreference.Key, userPreference.Value);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void AddArguments(KeyValuePair<string, object> chromeCapability)
        {
            try
            {
                var args = JsonConvert.DeserializeObject<string[]>(chromeCapability.Value.ToString()).ToList();
                ChromeOptions.AddArguments(args.ToArray());
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void AddCloudOptions(KeyValuePair<string, object> chromeCapability)
        {
            try
            {
                InitializeDefaultCloudOptions();
                var cloudOptions = new Dictionary<string, object>();

                if (chromeCapability.Key.Equals(MoonOptions))
                {
                   cloudOptions = cloudOptions.Union(DefaultMoonOptions).ToDictionary(d=>d.Key, d=>d.Value);
                }
                else if (chromeCapability.Key.Equals(SelenoidOptions))
                {
                    cloudOptions = cloudOptions.Union(DefaultSelenoidOptions).ToDictionary(d => d.Key, d => d.Value);
                }
                var testCloudOptions = JsonConvert.DeserializeObject<Dictionary<string, object>>(chromeCapability.Value.ToString());

                foreach (var testCloudOption in testCloudOptions)
                {
                    if (cloudOptions.ContainsKey(testCloudOption.Key))
                    {
                        cloudOptions[testCloudOption.Key] = testCloudOption.Value;
                    }
                    else
                    {
                        cloudOptions.Add(testCloudOption.Key, testCloudOption.Value);
                    }
                }
                ChromeOptions.AddAdditionalOption(chromeCapability.Key, cloudOptions);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void AddPageLoadStragegy(KeyValuePair<string, object> chromeCapability)
        { 
            try
            {
                var pageloadstrategies = JsonConvert.DeserializeObject<Dictionary<string, Object>>(chromeCapability.Value.ToString());
                foreach (var pageloadstrategy in pageloadstrategies)
                {
                    ChromeOptions.PageLoadStrategy = (PageLoadStrategy)Enum.Parse(typeof(PageLoadStrategy), pageloadstrategy.Value.ToString());

                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Adding Default Options

        private void AddDefaultCapablities()
        {
            ChromeOptions.AddArguments("--ignore-certificate-errors", "start-maximized");
            if(Settings.IsIncognito)
            {
                ChromeOptions.AddArguments("--incognito");
            }
            ChromeOptions.AddUserProfilePreference("profile.default_content_setting_values.cookies", 1);
            ChromeOptions.AddUserProfilePreference("profile.cookie_controls_mode", 0);
            ChromeOptions.AddUserProfilePreference("download.default_directory", DownloadDirectory);
            
            // Configure CDP support for Selenoid 1.18 compatibility
            AddCdpSupportForSelenoid();
        }

        /// <summary>
        /// Configures Chrome DevTools Protocol (CDP) support for Selenoid 1.18.
        /// Uses direct CDP connection instead of webSocketUrl capability for better compatibility.
        /// </summary>
        private void AddCdpSupportForSelenoid()
        {
            // Check if we're running on Selenoid remote execution
            bool isRemoteSelenoid = Settings.ExecutionType?.ToLower() == "remote" && 
                                  Settings.CloudOption?.ToLower() == "selenoid";

            if (isRemoteSelenoid)
            {
                // For Selenoid 1.18, configure Chrome for CDP without webSocketUrl capability
                // These arguments ensure Chrome DevTools Protocol is available
                ChromeOptions.AddArguments("--disable-gpu"); // Improve stability in containerized environments
                ChromeOptions.AddArguments("--no-sandbox"); // Required for Selenoid containers
                ChromeOptions.AddArguments("--disable-dev-shm-usage"); // Overcome limited resource problems
                ChromeOptions.AddArguments("--disable-web-security"); // Allow CDP connections
                
                // Enable logging for debugging purposes (optional)
                ChromeOptions.AddArguments("--enable-logging", "--log-level=0");
                
                // Note: webSocketUrl capability removed for Selenoid 1.18 compatibility
                // CDP connections will be established manually by building WebSocket URL
                // The BrowserNetworkLogsUtility handles creating the DevTools session
                Console.WriteLine("Selenoid 1.18 mode: CDP will be established manually via WebSocket URL construction");
            }
            else
            {
                // For other environments (local, Selenium Grid 4+, Moon), keep the webSocketUrl capability
                // Request that the server returns a WebSocket endpoint (BiDi / CDP) in the new session response
                // This enables framework-wide WebSocket (BiDi) support when the remote server supports it.
                ChromeOptions.AddAdditionalOption("webSocketUrl", true);
            }
        }

        #endregion
    }
}
