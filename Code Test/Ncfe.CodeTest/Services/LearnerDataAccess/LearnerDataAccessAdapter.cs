namespace Ncfe.CodeTest.Services.LearnerDataAccess
{
    public class LearnerDataAccessAdapter : ILearnerDataAccess
    {
        public LearnerResponse GetLearnerById(int learnerId)
            => new LearnerDataAccess().LoadLearner(learnerId);
    }
}