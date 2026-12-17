namespace Ncfe.CodeTest.Services.LearnerDataAccess
{
    public interface ILearnerDataAccess
    {
        LearnerResponse GetLearnerById(int learnerId);
    }
}