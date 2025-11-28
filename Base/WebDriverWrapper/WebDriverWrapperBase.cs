using ARIDotNetCoreAutomationFrameWork.Config;
using OpenQA.Selenium;

namespace ARIDotNetCoreAutomationFrameWork.Base.WebDriverWrapper
{
    /// <summary>
    /// Base class for all WebDriver wrapper classes
    /// </summary>
    internal abstract class WebDriverWrapperBase
    {
        #region Private Fields

        private const string RemoteExecutionType = "remote";

        #endregion

        #region Protected Internal Properties

        protected internal string RemoteServerUri => Settings.RemoteUrl + "/wd/hub";

        #endregion

        #region Protected Internal Methods
        protected internal bool IsRemoteWebDriver
        {
            get
            {
                if (Settings.ExecutionType.ToLower().Equals(RemoteExecutionType))
                {
                    return true;
                }
                return false;
            }
        }

        #endregion

        #region Abstract Method

        internal abstract WebDriver GetWebDriver(string testName);

        #endregion



    }
}
