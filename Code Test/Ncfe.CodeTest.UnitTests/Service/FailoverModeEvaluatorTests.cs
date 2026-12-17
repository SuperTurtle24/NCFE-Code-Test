using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Time.Testing;
using Moq;
using Ncfe.CodeTest.Classes;
using Ncfe.CodeTest.Services.FailoverEntryRepository;
using Ncfe.CodeTest.Services.FailoverModeEvaluator;
using Xunit;

namespace Ncfe.CodeTest.UnitTests.Service
{
    public class FailoverModeEvaluatorTests
    {
        private readonly Mock<IFailoverEntryRepository> _repo;
        private readonly FakeTimeProvider _time;
        private readonly FailoverSettings _settings;

        public FailoverModeEvaluatorTests()
        {
            _repo = new Mock<IFailoverEntryRepository>();

            _time = new FakeTimeProvider();
            _time.SetLocalTimeZone(TimeZoneInfo.Utc);
            _time.SetUtcNow(new DateTimeOffset(2026, 12, 17, 12, 0, 0, TimeSpan.Zero));

            _settings = new FailoverSettings
            {
                IsFailoverModeEnabled = true,
                FailedRequestThreshold = 100,
                FailureWindow = TimeSpan.FromMinutes(10)
            };
        }

        private DateTime Now
        {
            get { return _time.GetUtcNow().DateTime; }
        }

        private FailoverModeEvaluator CreateSut()
        {
            return new FailoverModeEvaluator(_repo.Object, _settings, _time);
        }

        private static List<FailoverEntry> Entries(int count, DateTime at)
        {
            return Enumerable.Range(0, count)
                .Select(_ => new FailoverEntry { DateTime = at })
                .ToList();
        }

        [Fact]
        public void Disabled_in_config_is_never_active_and_skips_repository()
        {
            _settings.IsFailoverModeEnabled = false;

            Assert.False(CreateSut().IsFailoverModeActive());
            _repo.VerifyNoOtherCalls();
        }

        [Fact]
        public void Failures_above_threshold_within_window_is_active()
        {
            _repo.Setup(r => r.GetFailOverEntries()).Returns(Entries(101, Now.AddMinutes(-1)));

            Assert.True(CreateSut().IsFailoverModeActive());
        }
        
        [Fact]
        public void Debug_values()
        {
            var entries = Entries(101, Now.AddMinutes(-1));
            _repo.Setup(r => r.GetFailOverEntries()).Returns(entries);

            var cutoff = _time.GetLocalNow().DateTime - _settings.FailureWindow;

            Assert.True(_settings.IsFailoverModeEnabled, "settings disabled");
            Assert.Equal(100, _settings.FailedRequestThreshold);
            Assert.True(entries[0].DateTime > cutoff, $"entry {entries[0].DateTime:O} vs cutoff {cutoff:O}");
            Assert.True(CreateSut().IsFailoverModeActive());
        }

        [Fact]
        public void Failures_equal_to_threshold_is_not_active()
        {
            _repo.Setup(r => r.GetFailOverEntries()).Returns(Entries(100, Now.AddMinutes(-1)));

            Assert.False(CreateSut().IsFailoverModeActive());
        }

        [Fact]
        public void Failures_outside_window_are_ignored()
        {
            _repo.Setup(r => r.GetFailOverEntries()).Returns(Entries(500, Now.AddMinutes(-11)));

            Assert.False(CreateSut().IsFailoverModeActive());
        }

        [Fact]
        public void Failures_age_out_as_time_advances()
        {
            _repo.Setup(r => r.GetFailOverEntries()).Returns(Entries(101, Now.AddMinutes(-5)));
            var sut = CreateSut();

            Assert.True(sut.IsFailoverModeActive());

            _time.Advance(TimeSpan.FromMinutes(6));

            Assert.False(sut.IsFailoverModeActive());
        }
    }
}