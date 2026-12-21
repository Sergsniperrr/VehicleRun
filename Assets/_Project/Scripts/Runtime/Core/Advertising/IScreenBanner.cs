using System;

namespace _Project.Core.Advertising
{
    public interface IScreenBanner
    {
        event Action Changed;

        bool IsVisible { get; }

        float HeightPixels { get; }
    }
}
