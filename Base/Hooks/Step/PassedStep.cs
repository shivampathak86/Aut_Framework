using AventStack.ExtentReports.Gherkin.Model;
using AventStack.ExtentReports;
using System;
using System.Collections.Generic;
using System.Text;
using Reqnroll;

namespace ARIDotNetCoreAutomationFrameWork.Base.Hooks.Step
{
    internal class PassedStep : IStep
    {
        #region fields
        private readonly ExtentTest _extentTest;
        private readonly ScenarioContext _scenarioContext;
        #endregion
        #region ctor
        internal PassedStep(ExtentTest extentTest, ScenarioContext scenarioContext)
        {
            _extentTest = extentTest;
            _scenarioContext = scenarioContext;
        }
        #endregion
        #region IStep Implementation
        void IStep.AndStep()
        {
            WritePassedStep<And>();
        }
        void IStep.GivenStep()
        {
            WritePassedStep<Given>();
        }
        void IStep.ThenStep()
        {
            WritePassedStep<Then>();
        }
        void IStep.WhenStep()
        {
            WritePassedStep<When>();
        }
        #endregion
        #region methods
        private void WritePassedStep<T>() where T : IGherkinFormatterModel
        {
            _extentTest.CreateNode<T>(_scenarioContext.StepContext.StepInfo.Text).Pass("Passed");
        }
        #endregion
    }
}
