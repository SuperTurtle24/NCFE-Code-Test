using System;
using Ncfe.CodeTest.Services.FailoverLearnerDataAccess;
using Ncfe.CodeTest.Services.FailoverModeEvaluator;
using Ncfe.CodeTest.Services.LearnerDataAccess;

namespace Ncfe.CodeTest.Services.Learners
{
    public class LearnerService : ILearnerService
    {
        private readonly IArchivedLearnerDataService _archivedDataService;
        private readonly ILearnerDataAccess _learnerDataAccess;
        private readonly IFailoverLearnerDataAccess _failoverDataAccess;
        private readonly IFailoverModeEvaluator _failoverEvaluator;

        public LearnerService(
            IArchivedLearnerDataService archivedDataService,
            ILearnerDataAccess learnerDataAccess,
            IFailoverLearnerDataAccess failoverDataAccess,
            IFailoverModeEvaluator failoverEvaluator)
        {
            _archivedDataService = archivedDataService ?? throw new ArgumentNullException(nameof(archivedDataService));
            _learnerDataAccess = learnerDataAccess ?? throw new ArgumentNullException(nameof(learnerDataAccess));
            _failoverDataAccess = failoverDataAccess ?? throw new ArgumentNullException(nameof(failoverDataAccess));
            _failoverEvaluator = failoverEvaluator ?? throw new ArgumentNullException(nameof(failoverEvaluator));
        }

        public Learner GetLearner(int learnerId, bool isLearnerArchived)
        {
            if (isLearnerArchived)
                return _archivedDataService.GetArchivedLearner(learnerId);

            var response = _failoverEvaluator.IsFailoverModeActive()
                ? _failoverDataAccess.GetLearnerById(learnerId)
                : _learnerDataAccess.GetLearnerById(learnerId);

            return response.IsArchived
                ? _archivedDataService.GetArchivedLearner(learnerId)
                : response.Learner;
        }
    }
}
