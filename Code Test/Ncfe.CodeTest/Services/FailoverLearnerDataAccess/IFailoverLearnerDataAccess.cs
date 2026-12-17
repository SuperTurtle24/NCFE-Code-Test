namespace Ncfe.CodeTest.Services.FailoverLearnerDataAccess
{
    public interface IFailoverLearnerDataAccess
    {
        LearnerResponse GetLearnerById(int learnerId);
    }
}