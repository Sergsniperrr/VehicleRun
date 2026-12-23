using UnityEngine;
using UnityEngine.UI;

namespace _Project.UI.Effects
{
    public class ShineEffectRect : BaseMeshEffect
    {
        protected override void OnEnable()
        {
            base.OnEnable();
            EnableCanvasChannel();
        }

        public override void ModifyMesh(VertexHelper vertexHelper)
        {
            if (IsActive() == false)
            {
                return;
            }

            Rect rect = graphic.rectTransform.rect;

            if (rect.width <= 0f || rect.height <= 0f)
            {
                return;
            }

            UIVertex vertex = new UIVertex();

            for (int index = 0; index < vertexHelper.currentVertCount; index++)
            {
                vertexHelper.PopulateUIVertex(ref vertex, index);

                float x = (vertex.position.x - rect.xMin) / rect.width;
                float y = (vertex.position.y - rect.yMin) / rect.height;
                vertex.uv1 = new Vector4(x, y, rect.width, rect.height);

                vertexHelper.SetUIVertex(vertex, index);
            }
        }

        private void EnableCanvasChannel()
        {
            Canvas canvas = graphic.canvas;

            if (canvas == null)
            {
                return;
            }

            if ((canvas.additionalShaderChannels & AdditionalCanvasShaderChannels.TexCoord1) != 0)
            {
                return;
            }

            canvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1;
            graphic.SetVerticesDirty();
        }
    }
}
