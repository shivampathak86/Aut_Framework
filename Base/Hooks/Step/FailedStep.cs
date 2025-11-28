using AventStack.ExtentReports.Gherkin.Model;
using AventStack.ExtentReports;
using Reqnroll;
using AventStack.ExtentReports.Model;

namespace ARIDotNetCoreAutomationFrameWork.Base.Hooks.Step
{
    internal class FailedStep : IStep
    {
        #region fields
        private readonly ScenarioContext _scenarioContext;
        private readonly ParallelConfig _parallelConfig;
        private readonly ExtentTest _extenTest;
        #endregion
        #region ctor
        internal FailedStep(ParallelConfig parallelConfig, ExtentTest extentTest, ScenarioContext scenarioContext)
        {
            _parallelConfig = parallelConfig;
            _extenTest = extentTest;
            _scenarioContext = scenarioContext;
        }
        #endregion
        #region IStep Implementaion
        void IStep.AndStep()
        {
            WriteFailedStep<And>();
        }
        void IStep.GivenStep()
        {
            WriteFailedStep<Given>();
        }
        void IStep.ThenStep()
        {
            WriteFailedStep<Then>();
        }
        void IStep.WhenStep()
        {
            WriteFailedStep<When>();
        }
        #endregion
        #region private
        private Media GetScreenShot()
        {
            return _parallelConfig.CaptureScreenshotAndReturnModel(_scenarioContext.ScenarioInfo.Title.Trim());
        }
        private void WriteFailedStep<T>() where T : IGherkinFormatterModel
        {
            _extenTest.CreateNode<T>(_scenarioContext.StepContext.StepInfo.Text).Fail(_scenarioContext.TestError.Message, GetScreenShot());
        }
        #endregion
    }
}
