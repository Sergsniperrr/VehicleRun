using System;
using _Project.Core.Time;
using Elora.SDK;

namespace _Project.Infrastructure.EloraSdk
{
    public class EloraClock : IClock
    {
        public DateTimeOffset Now
        {
            get
            {
                if (EloraSDK.IsCreated == false)
                {
                    return DateTimeOffset.UtcNow;
                }

                return EloraSDK.Time.Now;
            }
        }

        public bool IsServerTime => EloraSDK.IsCreated && EloraSDK.Time.IsServerTime;
    }
}
