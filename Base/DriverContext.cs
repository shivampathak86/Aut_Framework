namespace ARIDotNetCoreAutomationFrameWork.Base
{
    /// <summary>
    /// Set context for driver
    /// </summary>
    public class DriverContext
    {

        public readonly ParallelConfig _parellelConfig;

        /// <summary>
        /// Inject ParallelConfig
        /// </summary>
        /// <param name="parellelConfig">ParallelConfig reference</param>
        public DriverContext(ParallelConfig parellelConfig)
        {
            _parellelConfig = parellelConfig;
        }

        /// <summary>
        /// Set Url property for driver
        /// </summary>
        /// <param name="url">Application URL</param>
        public void GoToUrl(string url)
        {
            _parellelConfig.Driver.Url = url;
        }


        public static Browser Browser { get; set; }

    }
}
