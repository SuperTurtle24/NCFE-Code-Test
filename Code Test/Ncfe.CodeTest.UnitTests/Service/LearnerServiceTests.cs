using Moq;
using Ncfe.CodeTest.Services.FailoverLearnerDataAccess;
using Ncfe.CodeTest.Services.FailoverModeEvaluator;
using Ncfe.CodeTest.Services.LearnerDataAccess;
using Ncfe.CodeTest.Services.Learners;
using Xunit;

namespace Ncfe.CodeTest.UnitTests.Service
{
    public class LearnerServiceTests
    {
        private readonly Mock<IArchivedLearnerDataService> _archived = new Mock<IArchivedLearnerDataService>();
        private readonly Mock<ILearnerDataAccess> _primary = new Mock<ILearnerDataAccess>();
        private readonly Mock<IFailoverLearnerDataAccess> _failover = new Mock<IFailoverLearnerDataAccess>();
        private readonly Mock<IFailoverModeEvaluator> _evaluator = new Mock<IFailoverModeEvaluator>();

        private LearnerService CreateSut()
        {
            return new LearnerService(_archived.Object, _primary.Object, _failover.Object, _evaluator.Object);
        }

        [Fact]
        public void Archived_flag_returns_learner_from_archive_only()
        {
            var expected = new Learner { Id = 1 };
            _archived.Setup(a => a.GetArchivedLearner(1)).Returns(expected);

            var result = CreateSut().GetLearner(1, isLearnerArchived: true);

            Assert.Same(expected, result);
            _primary.VerifyNoOtherCalls();
            _failover.VerifyNoOtherCalls();
            _evaluator.VerifyNoOtherCalls();
        }

        [Fact]
        public void Not_in_failover_uses_primary_data_access()
        {
            var expected = new Learner { Id = 2 };
            _evaluator.Setup(e => e.IsFailoverModeActive()).Returns(false);
            _primary.Setup(p => p.GetLearnerById(2))
                    .Returns(new LearnerResponse { Learner = expected });

            var result = CreateSut().GetLearner(2, false);

            Assert.Same(expected, result);
            _failover.VerifyNoOtherCalls();
        }

        [Fact]
        public void In_failover_uses_failover_data_access()
        {
            var expected = new Learner { Id = 3 };
            _evaluator.Setup(e => e.IsFailoverModeActive()).Returns(true);
            _failover.Setup(f => f.GetLearnerById(3))
                     .Returns(new LearnerResponse { Learner = expected });

            var result = CreateSut().GetLearner(3, false);

            Assert.Same(expected, result);
            _primary.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Response_flagged_archived_falls_back_to_archive(bool failoverActive)
        {
            var archivedLearner = new Learner { Id = 4 };
            var response = new LearnerResponse { IsArchived = true };
            _evaluator.Setup(e => e.IsFailoverModeActive()).Returns(failoverActive);
            _primary.Setup(p => p.GetLearnerById(4)).Returns(response);
            _failover.Setup(f => f.GetLearnerById(4)).Returns(response);
            _archived.Setup(a => a.GetArchivedLearner(4)).Returns(archivedLearner);

            var result = CreateSut().GetLearner(4, false);

            Assert.Same(archivedLearner, result);
        }
    }
}