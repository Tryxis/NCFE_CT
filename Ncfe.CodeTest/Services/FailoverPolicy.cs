using System;
using System.Collections.Generic;
using System.Linq;
using Ncfe.CodeTest.Interfaces;
using Ncfe.CodeTest.Models;

namespace Ncfe.CodeTest.Services
{
    public class FailoverPolicy : IFailoverPolicy
    {
        private readonly IFailoverRepository _failoverRepository;
        private readonly IFailoverSettings _settings;
        private readonly Func<DateTime> _getCurrentTime;

        public FailoverPolicy
        (
            IFailoverRepository failoverRepository,
            IFailoverSettings settings,
            Func<DateTime> getCurrentTime
        )
        {
            _failoverRepository = failoverRepository;
            _settings = settings;
            _getCurrentTime = getCurrentTime;
        }

        public bool IsFailoverActive()
        {
            var failoverEntries = _failoverRepository.GetFailOverEntries() ?? new List<FailoverEntry>();
            var now = _getCurrentTime();
            var windowStart = now.ToUniversalTime() - _settings.FailedRequestWindow;
            var failedRequests = failoverEntries.Count(entry =>
                entry.DateTime.ToUniversalTime() > windowStart);

            return failedRequests > _settings.FailedRequestThreshold
                && _settings.IsFailoverModeEnabled;
        }
    }
}
