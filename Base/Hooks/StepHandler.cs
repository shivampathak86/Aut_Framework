using ARIDotNetCoreAutomationFrameWork.Base.Hooks.Step;
using AventStack.ExtentReports;
using System;
using System.Collections.Generic;
using System.Text;
using Reqnroll;

namespace ARIDotNetCoreAutomationFrameWork.Base.Hooks
{
    internal class StepHandler : IStepHandler
    {
        #region fields
        private readonly ExtentTest _extentTest;
        private readonly ScenarioContext _scenarioContext;
        private readonly ParallelConfig _parallelConfig;
        #endregion
        #region ctor
        internal StepHandler(ParallelConfig parallelConfig, ExtentTest scenarioName, ScenarioContext scenarioContext)
        {
            _parallelConfig = parallelConfig;
            _extentTest = scenarioName;
            _scenarioContext = scenarioContext;
        }
        #endregion
        #region IStepHandler Implementation
        IStep IStepHandler.ProvideStep()
        {
            if (_scenarioContext.TestError != null)
            {
                return new FailedStep(_parallelConfig, _extentTest, _scenarioContext);
            }
            else if (_scenarioContext.ScenarioExecutionStatus.Equals(ScenarioExecutionStatus.StepDefinitionPending))
            {
                return new SkippedStep(_extentTest, _scenarioContext);
            }
            return new PassedStep(_extentTest, _scenarioContext);
        }
        #endregion
    }
}
