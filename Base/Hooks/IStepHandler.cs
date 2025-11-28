using ARIDotNetCoreAutomationFrameWork.Base.Hooks.Step;

namespace ARIDotNetCoreAutomationFrameWork.Base.Hooks
{
    /// <summary>
    /// IStepHandler provide concrete implementation of IStep
    /// </summary>
    internal interface IStepHandler
    {
        IStep ProvideStep();
    }
}
