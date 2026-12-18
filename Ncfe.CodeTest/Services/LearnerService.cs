using System;
using Ncfe.CodeTest.Adapters;
using Ncfe.CodeTest.DataAccess;
using Ncfe.CodeTest.Interfaces;

namespace Ncfe.CodeTest.Services
{
    public class LearnerService
    {
        private readonly IArchivedDataService _archive;
        private readonly ILearnerDataAccess _mainStore;
        private readonly ILearnerDataAccess _failoverStore;
        private readonly IFailoverPolicy _failoverPolicy;

        // No DI container, so this sets up the real dependencies. 
        // Tests use the constructor below.
        public LearnerService(): this(
            archive: new ArchivedDataServiceAdapter(),
            mainStore: new LearnerDataAccessAdapter(),
            failoverStore: new FailoverLearnerDataAccessAdapter(),
            failoverPolicy: new FailoverPolicy
                (
                    new FailoverRepository(),
                    new FailoverSettings(),
                    () => DateTime.UtcNow
                )
            )
        {
        }

        public LearnerService
        (
            IArchivedDataService archive,
            ILearnerDataAccess mainStore,
            ILearnerDataAccess failoverStore,
            IFailoverPolicy failoverPolicy
        )
        {
            _archive = archive;
            _mainStore = mainStore;
            _failoverStore = failoverStore;
            _failoverPolicy = failoverPolicy;
        }

        public Learner GetLearner(int learnerId, bool isLearnerArchived)
        {
            if (isLearnerArchived)
            {
                return _archive.GetArchivedLearner(learnerId);
            }

            var source = _failoverPolicy.IsFailoverActive() ? _failoverStore : _mainStore;
            var response = source.LoadLearner(learnerId);

            if (response == null)
            {
                throw new InvalidOperationException("The learner data store returned no response.");
            }

            if (response.IsArchived)
            {
                return _archive.GetArchivedLearner(learnerId);
            }

            // Unclear if a missing learner means "not found" or something went wrong.
            // Throwing for now so a null doesn't sneak back to the caller.
            if (response.Learner == null)
            {
                throw new InvalidOperationException("The learner data store returned a response with no learner.");
            }

            return response.Learner;
        }
    }
}
