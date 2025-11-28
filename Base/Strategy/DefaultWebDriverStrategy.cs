using ARIDotNetCoreAutomationFrameWork.Config;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.IE;
using OpenQA.Selenium.Remote;
using OpenQA.Selenium.Safari;
using System;
using System.Collections.Generic;

namespace ARIDotNetCoreAutomationFrameWork.Base.Strategy
{
    /// <summary>
    /// This class provides default strategy for opening WebDriver based on user's choice. This strategy does not have ability to accept 
    /// dynamic WebDriver capabilities. This strategy will be deprecated in future.
    /// </summary>
    internal class DefaultWebDriverStrategy : IWebDriverStrategy
    {
        #region Private Fields

        private IDictionary<string, object> _moonOptions;
        private IDictionary<string, object> _selenoidOptions;
        private string _remoteServerUri = Settings.RemoteUrl + "/wd/hub";
        private string _downloadDirectory = AppDomain.CurrentDomain.BaseDirectory + "Downloads";

        #endregion

        #region IWebDriverStrategy Implementation

        public WebDriver OpenBrowser(string testName, BrowserType browserType)
        {
            InitializeCloudOptions(testName);

            switch (browserType)
            {
                case BrowserType.Chrome:
                    return InitializeChromeDriver();

                case BrowserType.Edge:
                    var eopt = new EdgeOptions();
                    if (Settings.ExecutionType.ToLower() == "remote")
                    {
                        AddCloudOptions(eopt);
                        return new RemoteWebDriver(new Uri(_remoteServerUri), eopt.ToCapabilities(), TimeSpan.FromSeconds(Settings.Timeout));
                    }
                    return new EdgeDriver(eopt);

                case BrowserType.Firefox:
                    var fopt = new FirefoxOptions
                    {
                        AcceptInsecureCertificates = true
                    };
                    fopt.SetPreference("browser.download.dir", _downloadDirectory);

                    if (Settings.ExecutionType.ToLower() == "remote")
                    {
                        AddCloudOptions(fopt);
                        return new RemoteWebDriver(new Uri(_remoteServerUri), fopt.ToCapabilities(), TimeSpan.FromSeconds(Settings.Timeout));
                    }
                    return new FirefoxDriver(FirefoxDriverService.CreateDefaultService(), fopt, TimeSpan.FromSeconds(Settings.Timeout));

                case BrowserType.IE:
                    var iopt = new InternetExplorerOptions
                    {
                        EnableNativeEvents = false,
                        IgnoreZoomLevel = true
                    };

                    if (Settings.ExecutionType.ToLower() == "remote")
                    {
                        AddCloudOptions(iopt);
                        return new RemoteWebDriver(new Uri(_remoteServerUri), iopt.ToCapabilities(), TimeSpan.FromSeconds(Settings.Timeout));
                    }
                    return new InternetExplorerDriver(InternetExplorerDriverService.CreateDefaultService(), iopt, TimeSpan.FromSeconds(Settings.Timeout));

                case BrowserType.Safari:
                    var sopt = new SafariOptions
                    {
                        AcceptInsecureCertificates = true
                    };

                    if (Settings.ExecutionType.ToLower() == "remote")
                    {
                        AddCloudOptions(sopt);
                        return new RemoteWebDriver(new Uri(_remoteServerUri), sopt.ToCapabilities(), TimeSpan.FromSeconds(Settings.Timeout));
                    }
                    return new SafariDriver(SafariDriverService.CreateDefaultService(), sopt, TimeSpan.FromSeconds(Settings.Timeout));

                case BrowserType.Android:
                    var coptA = new ChromeOptions
                    {
                        BrowserVersion = Settings.BrowserVersion
                    };
                    return new RemoteWebDriver(new Uri(_remoteServerUri), coptA.ToCapabilities(), TimeSpan.FromSeconds(Settings.Timeout));

                default:
                    return InitializeChromeDriver();
            }
        }

        #endregion

        #region Private Methods

        private WebDriver InitializeChromeDriver()
        {
            var copt = new ChromeOptions();
            copt.AddArguments("--ignore-certificate-errors", "start-maximized");

            if (Settings.IsIncognito)
                copt.AddArguments("--incognito");

            copt.AddUserProfilePreference("profile.default_content_setting_values.cookies", 1);
            copt.AddUserProfilePreference("profile.cookie_controls_mode", 0);
            copt.AddUserProfilePreference("download.default_directory", _downloadDirectory);

            if (Settings.ExecutionType.ToLower() == "remote")
            {
                AddCloudOptions(copt);
                return new RemoteWebDriver(new Uri(_remoteServerUri), copt.ToCapabilities(), TimeSpan.FromSeconds(Settings.Timeout));
            }

            return new ChromeDriver(ChromeDriverService.CreateDefaultService(), copt, TimeSpan.FromSeconds(Settings.Timeout));
        }

        private void InitializeCloudOptions(string testName)
        {
            _moonOptions = new Dictionary<string, object>
            {
                { "enableVnc", true },
                { "name", testName },
                { "videoName", $"{testName}.mp4" },
                { "enableVideo", true }
            };

            _selenoidOptions = new Dictionary<string, object>
            {
                { "EnableVnc", true },
                { "Name", testName },
                { "VideoName", $"{testName}.mp4" },
                { "EnableVideo", true }
            };
        }

        private void AddCloudOptions(DriverOptions options)
        {
            if (Settings.CloudOption.ToLower() == "selenoid")
                options.AddAdditionalOption("selenoid:options", _selenoidOptions);
            else
                options.AddAdditionalOption("moon:options", _moonOptions);
        }

        #endregion
    }
}
