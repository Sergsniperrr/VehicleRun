using _Project.Core.Time;
using Elora.SDK;

namespace _Project.Infrastructure.Time
{
    public class TimeService : ITimeService
    {
        public float DeltaTime => UnityEngine.Time.deltaTime;

        public float Time => UnityEngine.Time.time;

        public float Scale
        {
            get => EloraSDK.Time.Scale;
            set => EloraSDK.Time.Scale = value;
        }

        public bool CanSetScale => EloraSDK.IsCreated;
    }
}
