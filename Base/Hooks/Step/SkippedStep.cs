using AventStack.ExtentReports.Gherkin.Model;
using AventStack.ExtentReports;
using System;
using System.Collections.Generic;
using System.Text;
using Reqnroll;

namespace ARIDotNetCoreAutomationFrameWork.Base.Hooks.Step
{
    internal class SkippedStep : IStep
    {
        #region fields
        private readonly ExtentTest _extentTest;
        private readonly ScenarioContext _scenarioContext;
        #endregion
        #region ctor
        internal SkippedStep(ExtentTest extentTest, ScenarioContext scenarioContext)
        {
            _extentTest = extentTest;
            _scenarioContext = scenarioContext;
        }
        #endregion
        #region IStep Implementation
        void IStep.AndStep()
        {
            WriteSkippedStep<And>();
        }
        void IStep.GivenStep()
        {
            WriteSkippedStep<Given>();
        }
        void IStep.ThenStep()
        {
            WriteSkippedStep<Then>();
        }
        void IStep.WhenStep()
        {
            WriteSkippedStep<When>();
        }
        #endregion
        #region methods
        private void WriteSkippedStep<T>() where T : IGherkinFormatterModel
        {
            _extentTest.CreateNode<T>(_scenarioContext.StepContext.StepInfo.Text).Skip($"{_scenarioContext.StepContext.StepInfo.Text} has step defination pending");
        }
        #endregion
    }
}
