using System;
using System.Linq;
using Ncfe.CodeTest.Classes;
using Ncfe.CodeTest.Services.FailoverEntryRepository;

namespace Ncfe.CodeTest.Services.FailoverModeEvaluator
{
    public class FailoverModeEvaluator
    {
        private readonly IFailoverEntryRepository _repository;
        private readonly FailoverSettings _settings;
        private readonly TimeProvider _timeProvider;

        public FailoverModeEvaluator(
            IFailoverEntryRepository repository,
            FailoverSettings settings,
            TimeProvider timeProvider)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
        }

        public bool IsFailoverModeActive()
        {
            if (!_settings.IsFailoverModeEnabled)
                return false;

            var cutoff = _timeProvider.GetUtcNow().DateTime - _settings.FailureWindow;
            var recentFailures = _repository.GetFailOverEntries().Count(e => e.DateTime > cutoff);

            return recentFailures > _settings.FailedRequestThreshold;
        }
    }
}