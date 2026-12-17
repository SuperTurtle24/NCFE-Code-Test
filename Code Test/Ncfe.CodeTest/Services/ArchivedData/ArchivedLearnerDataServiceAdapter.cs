namespace Ncfe.CodeTest.Services.ArchivedData
{
    public class ArchivedLearnerDataServiceAdapter : IArchivedLearnerDataService
    {
        public Learner GetArchivedLearner(int learnerId)
            => new ArchivedDataService().GetArchivedLearner(learnerId);
    }
}