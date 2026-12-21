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

        public event Action Changed;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
        }

        private void Start()
        {
            if (_banner == null)
            {
                throw new InvalidOperationException(nameof(_banner));
            }

            _banner.Changed += OnBannerChanged;
            ApplyInset();
        }

        private void OnDestroy()
        {
            if (_banner != null)
            {
                _banner.Changed -= OnBannerChanged;
            }
        }

        [Inject]
        public void Construct(IScreenBanner banner)
        {
            _banner = banner ?? throw new ArgumentNullException(nameof(banner));
        }

        private void ApplyInset()
        {
            float height = _banner.HeightPixels;
            float inset = Screen.height > 0 ? Mathf.Clamp01(height / Screen.height) : 0f;
            _camera.rect = new Rect(0f, inset, 1f, 1f - inset);
            Changed?.Invoke();
        }

        private void OnBannerChanged()
        {
            ApplyInset();
        }
    }
}
