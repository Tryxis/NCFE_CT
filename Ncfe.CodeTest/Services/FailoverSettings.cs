using System;
using System.Configuration;
using Ncfe.CodeTest.Interfaces;

namespace Ncfe.CodeTest.Services
{
    public class FailoverSettings : IFailoverSettings
    {
        public bool IsFailoverModeEnabled =>
            bool.TryParse(ConfigurationManager.AppSettings["IsFailoverModeEnabled"], out var isEnabled)
            && isEnabled;

        public int FailedRequestThreshold => 100;

        public TimeSpan FailedRequestWindow => TimeSpan.FromMinutes(10);
    }
}
