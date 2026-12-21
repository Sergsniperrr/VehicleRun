using System;
using UnityEngine;

namespace _Project.UI.Viewport
{
    public class ScreenBottomAnchor : MonoBehaviour
    {
        [SerializeField] private Camera _camera;
        [SerializeField] private WorldWidthFitter _fitter;
        [SerializeField] private float _offsetFromBottom = 1.11f;

        private void Start()
        {
            if (_camera == null)
            {
                throw new InvalidOperationException(nameof(_camera));
            }

            if (_fitter == null)
            {
                throw new InvalidOperationException(nameof(_fitter));
            }

            _fitter.Changed += OnFitterChanged;
            Apply();
        }

        private void OnDestroy()
        {
            if (_fitter != null)
            {
                _fitter.Changed -= OnFitterChanged;
            }
        }

        private void Apply()
        {
            float bottom = _camera.transform.position.y - _camera.orthographicSize;
            Vector3 position = transform.position;
            position.y = bottom + _offsetFromBottom;
            transform.position = position;
        }

        private void OnFitterChanged()
        {
            Apply();
        }
    }
}
