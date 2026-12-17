using System;

namespace Ncfe.CodeTest.Classes
{
    public class FailoverSettings
    {
        public bool IsFailoverModeEnabled { get; set; }
        public int FailedRequestThreshold { get; set; } = 100;
        public TimeSpan FailureWindow { get; set; } = TimeSpan.FromMinutes(10);
    }
}