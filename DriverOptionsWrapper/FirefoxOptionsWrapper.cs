using ARIDotNetCoreAutomationFrameWork.BrowserOptionsWrapper;
using ARIDotNetCoreAutomationFrameWork.Helpers;
using Newtonsoft.Json;
using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ARIDotNetCoreAutomationFrameWork.BrowserWrapper
{
    /// <summary>
    ///  Wrapper class for FirefoxOptions to accept capabilities provided from test and set in FirefoxOptions class
    /// </summary>
    internal class FirefoxOptionsWrapper : DriverOptionsWrapperBase
    {

        #region Ctor

        internal FirefoxOptionsWrapper(string testName, Dictionary<string, object> firefoxCapabilities) :base(testName, firefoxCapabilities)
        {
            FirefoxOptions = new FirefoxOptions();
            BuildOptions();
        }

        #endregion

        #region Internal
        
        internal FirefoxOptions FirefoxOptions { get; }

        #endregion

        #region Overidden Methods

        protected internal override ICapabilities GetAddedCapabilities()
        {
            return FirefoxOptions.ToCapabilities();
        }

        protected internal override DriverOptions GetDriverOptions()
        {
            return FirefoxOptions;
        }
        #endregion

        #region Build Firefox Capabilities

        private void BuildOptions()
        {
            try
            {
                AddDefaultCapablities();
                foreach (var firefoxCapability in BrowserCapabilities)
                {
                    if (firefoxCapability.Key.Equals(PageloadStrategy))
                    {
                        AddPageLoadStrategy(firefoxCapability);
                        continue;
                    }
                    if (string.IsNullOrEmpty(firefoxCapability.Key))
                    {
                        continue;
                    }

                    if (firefoxCapability.Value == null)
                    {
                        continue;
                    }

                    if (firefoxCapability.Key.Equals(Arguments))
                    {
                        AddArguments(firefoxCapability);
                        continue;

                    }
                    if (firefoxCapability.Key.Equals(Extensions))
                    {
                        AddExtensions(firefoxCapability);

                    }
                    if (firefoxCapability.Key.Equals(Preferences))
                    {
                        AddPreferences(firefoxCapability);
                        continue;

                    }
                    if (firefoxCapability.Key.Equals(SelenoidOptions) || firefoxCapability.Key.Equals(MoonOptions))
                    {
                        AddCloudOptions(firefoxCapability);
                        continue;
                    }
                    if (firefoxCapability.Key.Equals(GlobalCapability))
                    {
                        AddGlobalCapability(firefoxCapability);
                        continue;

                    }
                    else
                    {
                        FirefoxOptions.AddAdditionalFirefoxOption(firefoxCapability.Key, firefoxCapability.Value);
                        continue;
                    }
                }
            }
            catch(Exception)
            {
                throw;
            }
        }

        #endregion

        #region Adding Firefox Capabilities

        private void AddExtensions(KeyValuePair<string, object> firefoxCapabilities)
        {
            try
            {
                var extensions = JsonConvert.DeserializeObject<string[]>(firefoxCapabilities.Value.ToString());
                var profile = new FirefoxProfile();
                foreach (var extension in extensions)
                {
                    profile.AddExtension(extension);
                }
                FirefoxOptions.Profile = profile;
            }
            catch(Exception)
            {
                throw;
            }
        }

        private void AddGlobalCapability(KeyValuePair<string, object> firefoxCapabilities)
        {
            try
            {
                var capablities = JsonConvert.DeserializeObject<Dictionary<string, object>>(firefoxCapabilities.Value.ToString());
                foreach (var capability in capablities)
                {
                    FirefoxOptions.AddAdditionalOption(capability.Key, capability.Value);
                }
            }
            catch(Exception)
            {
                throw;
            }
        }

        private void AddPreferences(KeyValuePair<string, object> firefoxCapabilities)
        {
            try
            {
                var testPreferences = JsonConvert.DeserializeObject<Dictionary<string, object>>(firefoxCapabilities.Value.ToString());
                foreach (var testPreference in testPreferences)
                {
                    if (bool.TryParse(firefoxCapabilities.Value.ToString(), out var value))
                    {
                        FirefoxOptions.SetPreference(testPreference.Key, value);
                    }
                    if (!string.IsNullOrEmpty(firefoxCapabilities.Value.ToString()))
                    {
                        FirefoxOptions.SetPreference(testPreference.Key, firefoxCapabilities.Value.ToString());
                    }
                    if (int.TryParse(firefoxCapabilities.Value.ToString(), out int intValue))
                    {
                        FirefoxOptions.SetPreference(testPreference.Key, intValue);
                    }

                    if (double.TryParse(firefoxCapabilities.Value.ToString(), out double doubleValue))
                    {
                        FirefoxOptions.SetPreference(testPreference.Key, doubleValue);
                    }
                }
            }
            catch (Exception) 
            {
                throw;
            }
        }

        private void AddArguments(KeyValuePair<string, object> firefoxCapabilities)
        {
            try
            {
                var args = JsonConvert.DeserializeObject<string[]>(firefoxCapabilities.Value.ToString()).ToList();
                FirefoxOptions.AddArguments(args.ToArray());
            }
           catch(Exception)
            {
                throw;
            }
        }

        private void AddCloudOptions(KeyValuePair<string, object> firefoxCapabilities)
        {
            try
            {
                InitializeDefaultCloudOptions();
                var cloudOptions = new Dictionary<string, object>();

                if (firefoxCapabilities.Key.Equals(MoonOptions))
                {
                    cloudOptions = cloudOptions.Union(DefaultMoonOptions).ToDictionary(d => d.Key, d => d.Value);
                }
                else if (firefoxCapabilities.Key.Equals(SelenoidOptions))
                {
                    cloudOptions = cloudOptions.Union(DefaultSelenoidOptions).ToDictionary(d => d.Key, d => d.Value);
                }
                var testCloudOptions = JsonConvert.DeserializeObject<Dictionary<string, object>>(firefoxCapabilities.Value.ToString());
                foreach (var tesCloudOption in testCloudOptions)
                {
                    if (cloudOptions.ContainsKey(tesCloudOption.Key))
                    {
                        cloudOptions[tesCloudOption.Key] = tesCloudOption.Value;
                    }
                    else
                    {
                        cloudOptions.Add(tesCloudOption.Key, tesCloudOption.Value);
                    }
                }
                FirefoxOptions.AddAdditionalOption(firefoxCapabilities.Key, cloudOptions);
            }
            catch(Exception)
            {
                throw;
            }
        }

        #endregion

        #region Adding Default Options
        private void AddDefaultCapablities()
        {
            FirefoxOptions.AcceptInsecureCertificates = true;
            FirefoxOptions.AddArgument("--start-maximized");
            FirefoxOptions.SetPreference("browser.download.folderList", 2);
            FirefoxOptions.SetPreference("download.default_directory", DownloadDirectory);
        }

        private void AddPageLoadStrategy(KeyValuePair<string, object> firefoxCapability)
        {
            try
            {
                var capablities = JsonConvert.DeserializeObject<Dictionary<string, object>>(firefoxCapability.Value.ToString());
                foreach (var capability in capablities)
                {
                    FirefoxOptions.PageLoadStrategy = (PageLoadStrategy)Enum.Parse(typeof(PageLoadStrategy), capability.Value.ToString());
                }
            }
            catch (Exception e)
            {
                LogHelpers.Write("An error occurred while adding the page load strategy to FirefoxOptions. " + e.Message);
            }
        }
        #endregion
    }
}
