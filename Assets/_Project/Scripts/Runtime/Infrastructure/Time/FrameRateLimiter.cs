using UnityEngine;
using VContainer.Unity;

namespace _Project.Infrastructure.Time
{
    public class FrameRateLimiter : IStartable
    {
        private const int TargetFrameRate = 60;

        public void Start()
        {
            Application.targetFrameRate = TargetFrameRate;
        }
    }
}
