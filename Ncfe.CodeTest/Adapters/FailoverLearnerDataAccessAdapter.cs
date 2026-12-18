using Ncfe.CodeTest.Interfaces;

namespace Ncfe.CodeTest.Adapters
{
    public class FailoverLearnerDataAccessAdapter : ILearnerDataAccess
    {
        public LearnerResponse LoadLearner(int learnerId)
        {
            return FailoverLearnerDataAccess.GetLearnerById(learnerId);
        }
    }
}
