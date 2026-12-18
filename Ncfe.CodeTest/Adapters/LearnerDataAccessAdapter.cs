using Ncfe.CodeTest.Interfaces;

namespace Ncfe.CodeTest.Adapters
{
    public class LearnerDataAccessAdapter : ILearnerDataAccess
    {
        private readonly LearnerDataAccess _learnerDataAccess = new LearnerDataAccess();

        public LearnerResponse LoadLearner(int learnerId)
        {
            return _learnerDataAccess.LoadLearner(learnerId);
        }
    }
}
