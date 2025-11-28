using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.IO;

namespace ARIDotNetCoreAutomationFrameWork.BrowserOptionsWrapper
{
    /// <summary>
    /// Base class for all Driver options class
    /// </summary>
    internal abstract class DriverOptionsWrapperBase
    {
        #region Common Capabilities

        protected internal const string Arguments = "args";

        protected internal const string Extensions = "extensions";

        protected internal const string Preferences = "prefs";

        protected internal const string SelenoidOptions = "selenoid:options";

        protected internal const string GlobalCapability = "globalcapability";

        protected internal const string MoonOptions = "moon:options";
        protected internal const string PageloadStrategy = "pageloadstrategy";

        #endregion

        #region Ctor
        protected internal DriverOptionsWrapperBase(string testName, Dictionary<string, object> Capabilities)
        {
            TestName = testName;
            BrowserCapabilities = Capabilities;
        }

        #endregion

        #region Protected Properties

        protected internal string TestName { get; }
        protected internal Dictionary<string, object> BrowserCapabilities { get; }
        protected internal string DownloadDirectory => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Downloads");
        protected internal Dictionary<string, object> DefaultSelenoidOptions { get; private set; }
        protected internal Dictionary<string, object> DefaultMoonOptions { get; private set; }


        #endregion

        #region Protected Methods

        protected void InitializeDefaultCloudOptions()
        {
            DefaultSelenoidOptions = new Dictionary<string, object>()
                {
                    { "VideoName", TestName + ".mp4"},
                    { "EnableVideo", true },
                    { "Name", TestName},
                    { "EnableVnc", true }
                };

            DefaultMoonOptions = new Dictionary<string, object>()
            {
                { "enableVnc", true },
                { "name", TestName },
                { "videoName", TestName + ".mp4" },
                { "enableVideo", true }
            };
        }
        #endregion

        #region Abstract Methods

        protected internal abstract ICapabilities GetAddedCapabilities();
        protected internal abstract DriverOptions GetDriverOptions();

        #endregion

    }
}
