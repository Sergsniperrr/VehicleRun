using System;
using UnityEngine;

namespace _Project.UI.Viewport
{
    [RequireComponent(typeof(Camera))]
    public class WorldWidthFitter : MonoBehaviour
    {
        [SerializeField] private BannerSafeAreaView _safeArea;
        [SerializeField] private float _minVisibleWidth = 10.8f;
        [SerializeField] private float _baseOrthographicSize = 9.6f;

        private Camera _camera;

        public event Action Changed;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
        }

        private void Start()
        {
            if (_safeArea == null)
            {
                throw new InvalidOperationException(nameof(_safeArea));
            }

            _safeArea.Changed += OnSafeAreaChanged;
            Fit();
        }

        private void OnDestroy()
        {
            if (_safeArea != null)
            {
                _safeArea.Changed -= OnSafeAreaChanged;
            }
        }

        private void Fit()
        {
            float aspect = _camera.aspect;

            if (aspect <= 0)
            {
                return;
            }

            float sizeForWidth = _minVisibleWidth / 2f / aspect;
            _camera.orthographicSize = Mathf.Max(_baseOrthographicSize, sizeForWidth);
            Changed?.Invoke();
        }

        private void OnSafeAreaChanged()
        {
            Fit();
        }
    }
}
