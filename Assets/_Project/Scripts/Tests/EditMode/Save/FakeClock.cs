using System;
using _Project.Core.Time;

namespace _Project.Tests.EditMode.Save
{
    public class FakeClock : IClock
    {
        public DateTimeOffset Now { get; set; } = DateTimeOffset.FromUnixTimeSeconds(0);

        public bool IsServerTime { get; set; }

        public void Advance(TimeSpan time)
        {
            Now += time;
        }
    }
}
