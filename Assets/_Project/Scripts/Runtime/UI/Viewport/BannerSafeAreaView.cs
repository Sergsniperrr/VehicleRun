using System;
using _Project.Core.Advertising;
using UnityEngine;
using VContainer;

namespace _Project.UI.Viewport
{
    [RequireComponent(typeof(Camera))]
    public class BannerSafeAreaView : MonoBehaviour
    {
        private IScreenBanner _banner;
        private Camera _camera;
        private float _appliedHeight = -1f;
        private int _appliedScreenHeight;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
        }

        private void Update()
        {
            ApplyInset();
        }

        [Inject]
        public void Construct(IScreenBanner banner)
        {
            _banner = banner ?? throw new ArgumentNullException(nameof(banner));
        }

        private void ApplyInset()
        {
            float height = _banner.HeightPixels;

            if (Mathf.Approximately(height, _appliedHeight) && _appliedScreenHeight == Screen.height)
            {
                return;
            }

            _appliedHeight = height;
            _appliedScreenHeight = Screen.height;

            float inset = Screen.height > 0 ? Mathf.Clamp01(height / Screen.height) : 0f;
            _camera.rect = new Rect(0f, inset, 1f, 1f - inset);
        }
    }
}
