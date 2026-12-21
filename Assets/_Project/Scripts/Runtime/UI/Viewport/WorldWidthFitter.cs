using UnityEngine;

namespace _Project.UI.Viewport
{
    [RequireComponent(typeof(Camera))]
    public class WorldWidthFitter : MonoBehaviour
    {
        [SerializeField] private float _minVisibleWidth = 10.8f;
        [SerializeField] private float _baseOrthographicSize = 9.6f;

        private Camera _camera;
        private float _appliedAspect = -1f;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
        }

        private void LateUpdate()
        {
            Fit();
        }

        private void Fit()
        {
            float aspect = _camera.aspect;

            if (aspect <= 0 || Mathf.Approximately(aspect, _appliedAspect))
            {
                return;
            }

            _appliedAspect = aspect;
            float sizeForWidth = _minVisibleWidth / 2f / aspect;
            _camera.orthographicSize = Mathf.Max(_baseOrthographicSize, sizeForWidth);
        }
    }
}
