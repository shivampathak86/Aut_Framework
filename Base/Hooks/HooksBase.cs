using ARIDotNetCoreAutomationFrameWork.Base.Hooks.Step;
using ARIDotNetCoreAutomationFrameWork.Base.Strategy;
using ARIDotNetCoreAutomationFrameWork.Config;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Gherkin.Model;
using System;
using System.Collections.Generic;
using Reqnroll;

namespace ARIDotNetCoreAutomationFrameWork.Base.Hooks
{
    /// <summary>
    /// This class is an altenate for TestInitializeHook where test project can override  BeforeScenario, AfterScenario, BeforeStep and AfterStep
    /// </summary>
    public abstract class HooksBase : Steps
    {
        #region Fields

        private const string ApiTest = "ApiTest";

        #endregion

        #region Ctor
        /// <summary>
        /// The constructor injects ParallelConfig, FeatureContext and ScenarioContext
        /// </summary>
        /// <param name="parallelConfig"></param>
        /// <param name="featureContext"></param>
        /// <param name="scenarioContext"></param>
        public HooksBase(ParallelConfig parallelConfig, FeatureContext featureContext, ScenarioContext scenarioContext)
        {
            ParallelConfig = parallelConfig;
            FeatureContext = featureContext;
            ScenarioContext = scenarioContext;
        }

        #endregion

        #region Hooks


        /// <summary>
        /// BeforScenario method. Test Project(s) can also override this if they need something specific.
        /// </summary>
        [BeforeScenario]
        public virtual void BeforScenario()
        {
            try
            {
                InitializeExtentReporter();
                InitializeSettings(ScenarioContext.ScenarioInfo.Title);

                //Get feature Name
                FeatureName = ExtentReports.CreateTest<Feature>(FeatureContext.FeatureInfo.Title + " : " + ScenarioContext.ScenarioInfo.Title);

                //Create dynamic scenario name
                CurrentScenarioName = FeatureName.CreateNode<Scenario>(" : " + ScenarioContext.ScenarioInfo.Title);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// AfterScenario method. Test Project(s) can also override this if they need something specific.
        /// </summary>
        [AfterScenario]
        public virtual void AfterScenario()
        {
            try
            {
                if (!Settings.TestType.Equals(ApiTest))
                {
                    ParallelConfig.Driver.Quit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// BeforeStep method. Test Project(s) can also override this if they need something specific.
        /// </summary>
        [BeforeStep]
        public virtual void BeforeStep() { }

        /// <summary>
        /// AfterStep method. Test Project(s) can also override this if they need something specific.
        /// </summary>
        [AfterStep]
        public virtual void AfterStep()
        {
            try
            {
                IStepHandler stepHandler = new StepHandler(ParallelConfig, CurrentScenarioName, ScenarioContext);
                IStep step = stepHandler.ProvideStep();

                var stepType = ScenarioContext.StepContext.StepInfo.StepDefinitionType.ToString();

                var stepTypes = BuildStepTypes(step);
                if (stepTypes.ContainsKey(stepType))
                {
                    stepTypes[stepType].Invoke();
                }
            }
            catch (Exception)
            { 
                throw; 
            }
        }
        #endregion

        #region ExtentReports Properties

        protected static ExtentReports ExtentReports { get; set; }
        protected ExtentTest FeatureName { get; set; }
        protected new FeatureContext FeatureContext { get; }
        protected new ScenarioContext ScenarioContext { get; }
        protected ExtentTest CurrentScenarioName { get; set; }
        protected ParallelConfig ParallelConfig { get; }


        #endregion

        #region Protected

        /// <summary>
        /// This method will intialize WebDriver based on IsCustomCapabilities property, that a Test Project(s) decides.
        /// </summary>
        /// <param name="testName"></param>
        protected void InitializeSettings(string testName = "")
        {
            IWebDriverStrategy webDriverStategy;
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
                ParallelConfig.Driver = webDriverStategy.OpenBrowser(testName, Settings.BrowserType);
            }
        }

        #endregion

        #region Abstract

        /// <summary>
        /// Deriving class should override this method. This method will initialized all the Extent Reporter as these are static and are part BeforeTestRun Hook.
        /// </summary>
        protected abstract void InitializeExtentReporter();

        #endregion

        #region Private
        private IDictionary<string, Action> BuildStepTypes(IStep step)
        {
            var stepTypes = new Dictionary<string, Action>()
                {
                { "Given", () => step.GivenStep()},
                { "When", () => step.WhenStep()},
                { "Then", () => step.ThenStep()},
                { "And", () => step.AndStep()}
                };
            return stepTypes;
        }
        #endregion
    }


}
