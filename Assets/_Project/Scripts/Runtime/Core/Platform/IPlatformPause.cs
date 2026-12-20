using System;

namespace _Project.Core.Platform
{
    public interface IPlatformPause
    {
        bool IsAway { get; }

        event Action<bool> AwayChanged;
    }
}
