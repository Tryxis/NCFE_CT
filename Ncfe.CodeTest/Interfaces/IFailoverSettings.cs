using System;

namespace Ncfe.CodeTest.Interfaces
{
    public interface IFailoverSettings
    {
        bool IsFailoverModeEnabled { get; }
        int FailedRequestThreshold { get; }
        TimeSpan FailedRequestWindow { get; }
    }
}
