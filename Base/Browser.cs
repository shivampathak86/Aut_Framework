namespace ARIDotNetCoreAutomationFrameWork.Base
{
    /// <summary>
    /// Set browser for UI automation
    /// </summary>
    public class Browser
    {
        private readonly DriverContext driverContext;

        /// <summary>
        /// Inject DriverContext
        /// </summary>
        /// <param name="driver">DriverContext object</param>
        public Browser(DriverContext driver)
        {
            driverContext = driver;
        }

        /// <summary>
        /// Property to set browser for UI automation
        /// </summary>
        public BrowserType Type { get; set; }

    }

    /// <summary>
    /// Types of browser
    /// </summary>
    public enum BrowserType
    {
        Chrome,
        Firefox,
        Edge,
        IE,
        Opera,
        Safari,
        Android,
        Ios
    }
}
