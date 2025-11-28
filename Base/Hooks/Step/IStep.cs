namespace ARIDotNetCoreAutomationFrameWork.Base.Hooks.Step
{
    /// <summary>
    /// IStep defines types of steps
    /// </summary>
    internal interface IStep
    {
        void GivenStep();
        void WhenStep();
        void ThenStep();
        void AndStep();
    }
}
