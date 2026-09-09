// CÓDIGO NUEVO

using UnityEngine;
using UnityEngine.UI;

namespace Mediapipe.Unity
{
  [RequireComponent(typeof(CanvasRenderer))]
  internal sealed class ConnectionListOverlayGraphic : MaskableGraphic
  {
    private const float _WidthMultiplier = 10.0f;

    private ConnectionListAnnotation _source;

    public void Bind(ConnectionListAnnotation source)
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
        ConnectionAnnotation connection = _source[i];
        if (connection == null || !connection.isActiveInHierarchy || connection.lineWidth <= 0.0f)
        {
          continue;
        }

        Vector2 startPosition;
        Vector2 endPosition;
        if (!connection.TryGetLocalPositions(out startPosition, out endPosition))
        {
          continue;
        }

        UnityEngine.Color color = connection.color;
        AddLine(vertexHelper, startPosition, endPosition, connection.lineWidth, new UnityEngine.Color(color.r, color.g, color.b, color.a));
      }
    }

    private static void AddLine(VertexHelper vertexHelper, Vector2 startPosition, Vector2 endPosition, float lineWidth, UnityEngine.Color color)
    {
      Vector2 delta = endPosition - startPosition;
      if (delta.sqrMagnitude <= Mathf.Epsilon)
      {
        return;
      }

      float halfWidth = Mathf.Max(1.0f, lineWidth * _WidthMultiplier) * 0.5f;
      Vector2 perpendicular = new Vector2(-delta.y, delta.x).normalized * halfWidth;
      UIVertex vertex = UIVertex.simpleVert;
      vertex.color = color;

      int index = vertexHelper.currentVertCount;
      vertex.position = startPosition - perpendicular;
      vertexHelper.AddVert(vertex);
      vertex.position = startPosition + perpendicular;
      vertexHelper.AddVert(vertex);
      vertex.position = endPosition - perpendicular;
      vertexHelper.AddVert(vertex);
      vertex.position = endPosition + perpendicular;
      vertexHelper.AddVert(vertex);

      vertexHelper.AddTriangle(index, index + 1, index + 2);
      vertexHelper.AddTriangle(index + 2, index + 1, index + 3);
    }
  }
}
