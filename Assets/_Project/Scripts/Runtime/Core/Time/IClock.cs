using System;

namespace _Project.Core.Time
{
    public interface IClock
    {
        DateTimeOffset Now { get; }

        bool IsServerTime { get; }
    }
}
