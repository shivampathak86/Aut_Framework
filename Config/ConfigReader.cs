using System;
using System.IO;
using Microsoft.Extensions.Configuration;

namespace ARIDotNetCoreAutomationFrameWork.Config
{
    /// <summary>
    /// Read test automation configuration file
    /// </summary>
    public class ConfigReader
    {
        /// <summary>
        /// Read appsettings.json configuration file and set global variables in Settings class for batch execution
        /// </summary>
        public static void SetFrameworkSettings()
        {

            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json");

            IConfigurationRoot configurationRoot = builder.Build();
            TestSettings settings = configurationRoot.GetSection("testSettings").Get<TestSettings>();

            Settings.AUT = settings.AUT;
            Settings.TestType = settings.TestType;
            Settings.AppConnectionString = settings.AUTConnectionString;
            Settings.BrowserType = settings.Browser;
            Settings.LogPath = settings.LogPath;
            Settings.ExecutionType = settings.ExecutionType;
            Settings.CloudOption = settings.CloudOption;
            Settings.Timeout = Convert.ToInt32(settings.TimeOut);
            Settings.RemoteUrl = settings.RemoteUrl;
            Settings.Environment = settings.Environment;
            Settings.ApplicationCon = settings.SqlConnection;
            Settings.BrowserVersion = settings.BrowserVersion;
            Settings.BuildName = settings.Name;
            Settings.RemoteDir = settings.RemoteDir;
            Settings.IsLog = settings.IsLog;
            Settings.IsIncognito = settings.IsIncognito;
            Settings.IsCustomCapabilities = settings.IsCustomCapabilities;
        }
    }
}
