using System;
using System.Configuration;
using Ncfe.CodeTest.Classes;

namespace Ncfe.CodeTest.Services.FailoverModeEvaluator
{
    public static class FailoverSettingsFactory
    {
        // This would be called in our DI setup if we had one setup properly
        // since we don't it's mostly here to show how we could continue the config behaviour while still
        // being easy to test, this would be a snapshot so changes to config would not be noticed in here
        public static FailoverSettings FromAppConfig()
        {
            bool.TryParse(ConfigurationManager.AppSettings["IsFailoverModeEnabled"], out var enabled);

            var threshold = int.TryParse(ConfigurationManager.AppSettings["FailoverRequestThreshold"], out var t) ? t : 100;
            var minutes = int.TryParse(ConfigurationManager.AppSettings["FailoverWindowMinutes"], out var m) ? m : 10;

            return new FailoverSettings
            {
                IsFailoverModeEnabled = enabled,
                FailedRequestThreshold = threshold,
                FailureWindow = TimeSpan.FromMinutes(minutes)
            };
        }
    }
}