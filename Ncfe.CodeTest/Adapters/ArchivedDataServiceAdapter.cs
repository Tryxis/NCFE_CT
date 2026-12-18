using Ncfe.CodeTest.Interfaces;

namespace Ncfe.CodeTest.Adapters
{
    public class ArchivedDataServiceAdapter : IArchivedDataService
    {
        private readonly ArchivedDataService _archivedDataService = new ArchivedDataService();

        public Learner GetArchivedLearner(int learnerId)
        {
            return _archivedDataService.GetArchivedLearner(learnerId);
        }
    }
}
