// CÓDIGO NUEVO

using UnityEngine;
using UnityEngine.UI;

namespace Mediapipe.Unity
{
  [RequireComponent(typeof(CanvasRenderer))]
  internal sealed class PointListOverlayGraphic : MaskableGraphic
  {
    private const int _SegmentCount = 20;

    private PointListAnnotation _source;

    public void Bind(PointListAnnotation source)
    {
      if (_source == source)
      {
        return;
      }

      _source = source;
      SetAllDirty();
    }

    public void Refresh()
    {
      SetVerticesDirty();
      SetMaterialDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vertexHelper)
    {
      vertexHelper.Clear();
      if (_source == null || !_source.isActiveInHierarchy)
      {
        return;
      }

      for (int i = 0; i < _source.count; i++)
      {
        PointAnnotation point = _source[i];
        if (point == null || !point.isActiveInHierarchy || point.radius <= 0.0f)
        {
          continue;
        }

        UnityEngine.Color pointColor = point.color;
        AddCircle(vertexHelper, point.screenPosition, point.radius, new UnityEngine.Color(pointColor.r, pointColor.g, pointColor.b, pointColor.a));
      }
    }

    private static void AddCircle(VertexHelper vertexHelper, Vector2 center, float radius, UnityEngine.Color color)
    {
      int centerVertexIndex = vertexHelper.currentVertCount;
      UIVertex vertex = UIVertex.simpleVert;
      vertex.color = color;
      vertex.position = center;
      vertexHelper.AddVert(vertex);

      float angleStep = 2.0f * Mathf.PI / _SegmentCount;
      for (int i = 0; i <= _SegmentCount; i++)
      {
        float angle = i * angleStep;
        vertex.position = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
        vertexHelper.AddVert(vertex);
      }

      for (int i = 1; i <= _SegmentCount; i++)
      {
        vertexHelper.AddTriangle(centerVertexIndex, centerVertexIndex + i, centerVertexIndex + i + 1);
      }
    }
  }
}
