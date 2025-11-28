using ARIDotNetCoreAutomationFrameWork.Config;
using Reqnroll;
using ARIDotNetCoreAutomationFrameWork.Base.Strategy;

namespace ARIDotNetCoreAutomationFrameWork.Base
{
    /// <summary>
    /// Test initialization
    /// </summary>
    public class TestInitializeHook : Steps
    {
        #region Fields

        private readonly ParallelConfig _parallelConfig;
        private const string ApiTest = "ApiTest";

        #endregion

        /// <summary>
        /// Inject ParallelConfig
        /// </summary>
        /// <param name="parallelConfig">ParallelConfig reference</param>
        public TestInitializeHook(ParallelConfig parallelConfig)
        {
            _parallelConfig = parallelConfig;
        }

        /// <summary>Initialize global variables for batch execution and launch browser according to appsettings.json file</summary>
        /// <param name="testName">Scenario name</param>
        /// <param name="readConfig">Making call to ConfigReader as optional during browser initialization, by default configReader will be called.</param>
        /// <param name="browserType">browserType is type of BrowserType(enum) as optional during browser initialization, by default browserType will be null here. if you want to pass
        /// specific browser please pass browser as Firefox,Edge...etc else it will pick type from Settings</param>
        public void InitializeSettings(string testName = "", bool readConfig = true, BrowserType? browserType = null)
        {
            IWebDriverStrategy webDriverStategy;

            if (readConfig)
            {
                ConfigReader.SetFrameworkSettings();
            }

            if (!Settings.TestType.Equals(ApiTest))
            {
                if (Settings.IsCustomCapabilities)
                {
                    webDriverStategy = new TestSpecificWebDriverStrategy();
                }
                else
                {
                    webDriverStategy = new DefaultWebDriverStrategy();
                }
                // Use the optional browserType parameter if provided, otherwise fall back to Settings.BrowserType
                BrowserType typeToUse = browserType ?? Settings.BrowserType;
                _parallelConfig.Driver = webDriverStategy.OpenBrowser(testName, typeToUse);
            }
        }
    }
}
