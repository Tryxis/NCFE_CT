using System;
using System.Collections.Generic;
using System.Linq;
using Moq;
using Xunit;
using Ncfe.CodeTest.Interfaces;
using Ncfe.CodeTest.Models;
using Ncfe.CodeTest.Services;

namespace Ncfe.CodeTest.Tests
{
    public class FailoverPolicyTests
    {
        private static readonly DateTime Now =
            new DateTime(2024, 1, 15, 12, 0, 0, DateTimeKind.Utc);

        [Theory]
        [InlineData(0, false)]
        [InlineData(100, false)]
        [InlineData(101, true)]
        public void IsFailoverActive_RequiresMoreFailuresThanTheThreshold(int failureCount, bool expected)
        {
            var policy = CreatePolicy(failureCount, Now.AddMinutes(-1), true);

            Assert.Equal(expected, policy.IsFailoverActive());
        }

        [Theory]
        [InlineData(599, true)]
        [InlineData(600, false)]
        [InlineData(601, false)]
        public void IsFailoverActive_OnlyCountsFailuresInsideTheWindow(int ageInSeconds, bool expected)
        {
            var policy = CreatePolicy(101, Now.AddSeconds(-ageInSeconds), true);

            Assert.Equal(expected, policy.IsFailoverActive());
        }

        [Fact]
        public void IsFailoverActive_WhenSwitchedOff_IsFalseHoweverManyFailures()
        {
            var policy = CreatePolicy(1000, Now.AddMinutes(-1), false);

            Assert.False(policy.IsFailoverActive());
        }

        [Fact]
        public void IsFailoverActive_WhenRepositoryReturnsNull_IsFalse()
        {
            var repository = new Mock<IFailoverRepository>();
            repository.Setup(r => r.GetFailOverEntries()).Returns((List<FailoverEntry>)null);

            var settings = new Mock<IFailoverSettings>();
            settings.Setup(s => s.IsFailoverModeEnabled).Returns(true);

            var policy = new FailoverPolicy(repository.Object, settings.Object, () => Now);

            Assert.False(policy.IsFailoverActive());
        }

        private static FailoverPolicy CreatePolicy(int failureCount, DateTime failureTime, bool isEnabled)
        {
            var repository = new Mock<IFailoverRepository>();
            repository.Setup(r => r.GetFailOverEntries())
                .Returns(Enumerable.Range(0, failureCount)
                    .Select(_ => new FailoverEntry { DateTime = failureTime })
                    .ToList());

            var settings = new Mock<IFailoverSettings>();
            settings.Setup(s => s.IsFailoverModeEnabled).Returns(isEnabled);
            settings.Setup(s => s.FailedRequestThreshold).Returns(100);
            settings.Setup(s => s.FailedRequestWindow).Returns(TimeSpan.FromMinutes(10));

            return new FailoverPolicy(repository.Object, settings.Object, () => Now);
        }
    }
}
