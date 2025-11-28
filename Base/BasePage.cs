namespace ARIDotNetCoreAutomationFrameWork.Base
{
    public abstract class BasePage : Base
    {
        /// <summary>
        /// Base class for Pages
        /// </summary>
        /// <param name="parellelConfig">ParallelConfig reference</param>
        public BasePage(ParallelConfig parellelConfig) : base(parellelConfig)
        {
        }
    }
}
