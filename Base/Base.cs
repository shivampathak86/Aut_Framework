using System;

namespace ARIDotNetCoreAutomationFrameWork.Base
{
    /// <summary>
    /// Base class for automation
    /// </summary>
    public class Base
    {

        public readonly ParallelConfig _parallelConfig;

        /// <summary>
        /// Inject ParallelConfig reference to initiate base setting for execution
        /// </summary>
        /// <param name="parellelConfig">ParallelConfig reference</param>
        public Base(ParallelConfig parellelConfig)
        {
            _parallelConfig = parellelConfig;
        }

        /// <summary>
        /// Create instance of a Page
        /// </summary>
        /// <typeparam name="TPage">Generic Page object</typeparam>
        /// <returns>New instance of a TPage</returns>
        protected TPage GetInstance<TPage>() where TPage : BasePage, new()
        {
            return (TPage) Activator.CreateInstance(typeof(TPage));
        }

        /// <summary>
        /// Get instance of a Page
        /// </summary>
        /// <typeparam name="TPage">Generic Page object</typeparam>
        /// <returns>Instance of a TPage</returns>
        public TPage As<TPage>() where TPage : BasePage
        {
            return (TPage)this;
        }
    }
}
