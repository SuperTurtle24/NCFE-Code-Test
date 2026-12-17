namespace Ncfe.CodeTest.Services.FailoverLearnerDataAccess
{
    public class FailOverLeanerDataAccessAdapter : IFailoverLearnerDataAccess
    {
        public LearnerResponse GetLearnerById(int learnerId)
            => FailoverLearnerDataAccess.GetLearnerById(learnerId);
    }
}