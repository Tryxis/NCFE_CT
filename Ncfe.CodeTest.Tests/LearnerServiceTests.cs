using System;
using Moq;
using Xunit;
using Ncfe.CodeTest.Interfaces;
using Ncfe.CodeTest.Services;

namespace Ncfe.CodeTest.Tests
{
    public class LearnerServiceTests
    {
        private const int LearnerId = 42;

        private readonly Mock<IArchivedDataService> _archive = new Mock<IArchivedDataService>();
        private readonly Mock<ILearnerDataAccess> _mainStore = new Mock<ILearnerDataAccess>();
        private readonly Mock<ILearnerDataAccess> _failoverStore = new Mock<ILearnerDataAccess>();
        private readonly Mock<IFailoverPolicy> _failoverPolicy = new Mock<IFailoverPolicy>();
        private readonly LearnerService _service;

        public LearnerServiceTests()
        {
            _service = new LearnerService(
                _archive.Object,
                _mainStore.Object,
                _failoverStore.Object,
                _failoverPolicy.Object);
        }

        [Fact]
        public void GetLearner_WhenArchivedFlagIsSet_UsesOnlyTheArchive()
        {
            var expected = new Learner { Id = LearnerId };
            _archive.Setup(a => a.GetArchivedLearner(LearnerId)).Returns(expected);

            var result = _service.GetLearner(LearnerId, true);

            Assert.Same(expected, result);
            _failoverPolicy.Verify(p => p.IsFailoverActive(), Times.Never);
            _mainStore.Verify(s => s.LoadLearner(It.IsAny<int>()), Times.Never);
            _failoverStore.Verify(s => s.LoadLearner(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public void GetLearner_WhenFailoverIsInactive_UsesTheMainStore()
        {
            var expected = new Learner { Id = LearnerId };
            _failoverPolicy.Setup(p => p.IsFailoverActive()).Returns(false);
            _mainStore.Setup(s => s.LoadLearner(LearnerId))
                .Returns(new LearnerResponse { Learner = expected });

            var result = _service.GetLearner(LearnerId, false);

            Assert.Same(expected, result);
            _failoverStore.Verify(s => s.LoadLearner(It.IsAny<int>()), Times.Never);
            _archive.Verify(a => a.GetArchivedLearner(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public void GetLearner_WhenFailoverIsActive_UsesTheFailoverStore()
        {
            var expected = new Learner { Id = LearnerId };
            _failoverPolicy.Setup(p => p.IsFailoverActive()).Returns(true);
            _failoverStore.Setup(s => s.LoadLearner(LearnerId))
                .Returns(new LearnerResponse { Learner = expected });

            var result = _service.GetLearner(LearnerId, false);

            Assert.Same(expected, result);
            _mainStore.Verify(s => s.LoadLearner(It.IsAny<int>()), Times.Never);
            _archive.Verify(a => a.GetArchivedLearner(It.IsAny<int>()), Times.Never);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void GetLearner_WhenResponseIsArchived_ReturnsTheArchivedLearner(bool isFailoverActive)
        {
            var expected = new Learner { Id = LearnerId };
            var store = isFailoverActive ? _failoverStore : _mainStore;
            _failoverPolicy.Setup(p => p.IsFailoverActive()).Returns(isFailoverActive);
            store.Setup(s => s.LoadLearner(LearnerId))
                .Returns(new LearnerResponse { IsArchived = true, Learner = new Learner() });
            _archive.Setup(a => a.GetArchivedLearner(LearnerId)).Returns(expected);

            var result = _service.GetLearner(LearnerId, false);

            Assert.Same(expected, result);
        }

        [Fact]
        public void DefaultConstructor_CreatesAService()
        {
            Assert.NotNull(new LearnerService());
        }

        [Fact]
        public void GetLearner_WhenStoreReturnsNoResponse_ThrowsInvalidOperationException()
        {
            _failoverPolicy.Setup(p => p.IsFailoverActive()).Returns(false);
            _mainStore.Setup(s => s.LoadLearner(LearnerId))
                .Returns((LearnerResponse)null);

            Assert.Throws<InvalidOperationException>(
                () => _service.GetLearner(LearnerId, false));
        }

        [Fact]
        public void GetLearner_WhenResponseHasNoLearner_ThrowsInvalidOperationException()
        {
            _failoverPolicy.Setup(p => p.IsFailoverActive()).Returns(false);
            _mainStore.Setup(s => s.LoadLearner(LearnerId))
                .Returns(new LearnerResponse { IsArchived = false, Learner = null });

            Assert.Throws<InvalidOperationException>(
                () => _service.GetLearner(LearnerId, false));
        }

    }
}
