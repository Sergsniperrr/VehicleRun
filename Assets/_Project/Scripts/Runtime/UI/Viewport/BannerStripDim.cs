using UnityEngine;

namespace _Project.UI.Viewport
{
    [RequireComponent(typeof(Camera))]
    public class BannerStripDim : MonoBehaviour
    {
        private Camera _camera;
        private Color _clearColor;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            _clearColor = _camera.backgroundColor;
        }

        public void Show(Color dimColor, float alpha)
        {
            Color opaqueDim = new Color(dimColor.r, dimColor.g, dimColor.b, 1f);
            _camera.backgroundColor = Color.Lerp(_clearColor, opaqueDim, Mathf.Clamp01(dimColor.a * alpha));
        }

        public void Hide()
        {
            _camera.backgroundColor = _clearColor;
        }
    }
}
