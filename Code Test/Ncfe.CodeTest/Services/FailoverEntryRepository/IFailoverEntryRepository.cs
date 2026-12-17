using System.Collections.Generic;

namespace Ncfe.CodeTest.Services.FailoverEntryRepository
{
    public interface IFailoverEntryRepository
    {
        IEnumerable<FailoverEntry> GetFailOverEntries();
    }
}