using System.Collections.Generic;

namespace _Project.Core.Analytics
{
    public interface IAnalyticsTracker
    {
        void Track(string eventName);
        void Track(string eventName, Dictionary<string, string> eventData);
    }
}
