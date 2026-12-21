using System;
using UnityEngine;

namespace _Project.UI.Viewport
{
    public class ScreenBottomAnchor : MonoBehaviour
    {
        [SerializeField] private Camera _camera;
        [SerializeField] private float _offsetFromBottom = 1.11f;

        private float _appliedBottom;
        private bool _hasApplied;

        private void Awake()
        {
            if (_camera == null)
            {
                throw new InvalidOperationException(nameof(_camera));
            }
        }

        private void LateUpdate()
        {
            Apply();
        }

        private void Apply()
        {
            float bottom = _camera.transform.position.y - _camera.orthographicSize;

            if (_hasApplied && Mathf.Approximately(bottom, _appliedBottom))
            {
                return;
            }

            _appliedBottom = bottom;
            _hasApplied = true;
            Vector3 position = transform.position;
            position.y = bottom + _offsetFromBottom;
            transform.position = position;
        }
    }
}
