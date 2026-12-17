using Ncfe.CodeTest;

namespace Ncfe.CodeTest.Services.Learners
{
    public interface ILearnerService
    {
        Learner GetLearner(int learnerId, bool isLearnerArchived);
    }
}