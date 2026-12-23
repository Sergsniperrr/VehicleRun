using UnityEngine;
using VContainer.Unity;

namespace _Project.Infrastructure.Rendering
{
    public class ShineEffectClock : ITickable
    {
        private static readonly int UnscaledTimeId = Shader.PropertyToID("_UnscaledTime");

        public void Tick()
        {
            Shader.SetGlobalFloat(UnscaledTimeId, UnityEngine.Time.unscaledTime);
        }
    }
}
