using System;

namespace UnfitExpress.Residents
{
    public enum LocalAiProblem
    {
        NotRunning,
        ModelMissing,
        TooSlow,
        Failed
    }

    public sealed class LocalAiException : Exception
    {
        public LocalAiException(LocalAiProblem problem, string message, Exception inner = null) : base(message, inner)
        {
            Problem = problem;
        }

        public LocalAiProblem Problem { get; }
    }
}
