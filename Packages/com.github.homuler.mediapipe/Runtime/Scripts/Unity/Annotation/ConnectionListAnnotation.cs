// MODIFICADO RESPECTO AL CÓDIGO ORIGINAL

// Copyright (c) 2021 homuler
//
// Use of this source code is governed by an MIT-style
// license that can be found in the LICENSE file or at
// https://opensource.org/licenses/MIT.

using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Mediapipe.Unity
{
#pragma warning disable IDE0065
  using Color = UnityEngine.Color;
#pragma warning restore IDE0065

  public sealed class ConnectionListAnnotation : ListAnnotation<ConnectionAnnotation>
  {
    [SerializeField] private Color _color = Color.red;
    [SerializeField, Range(0, 1)] private float _lineWidth = 1.0f;

    public Color color => _color;
    public float lineWidth => _lineWidth;

    private RectTransform _overlayRectTransform;
    private ConnectionListOverlayGraphic _overlayGraphic;

    private void OnEnable()
    {
      RefreshOverlay();
    }

    private void OnDisable()
    {
      UpdateOverlayVisualState(false);
    }

    private void OnDestroy()
    {
      if (_overlayRectTransform != null)
      {
        Destroy(_overlayRectTransform.gameObject);
        _overlayRectTransform = null;
        _overlayGraphic = null;
      }
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
      if (!UnityEditor.PrefabUtility.IsPartOfAnyPrefab(this))
      {
        ApplyColor(_color);
        ApplyLineWidth(_lineWidth);
      }
    }
#endif

    public void Fill(IReadOnlyList<(int, int)> connections, PointListAnnotation points)
    {
      Draw(connections.Select(pair => new Connection(points[pair.Item1], points[pair.Item2])).ToList());
    }

    public void SetColor(Color color)
    {
      _color = color;
      ApplyColor(color);
      RefreshOverlay();
    }

    public void SetLineWidth(float lineWidth)
    {
      _lineWidth = lineWidth;
      ApplyLineWidth(lineWidth);
      RefreshOverlay();
    }

    public void Draw(IReadOnlyList<Connection> targets)
    {
      if (ActivateFor(targets))
      {
        CallActionForAll(targets, (annotation, target) => { if (annotation != null) { annotation.Draw(target); } });
        RefreshOverlay();
      }
    }

    public void Redraw()
    {
      foreach (var connection in children)
      {
        if (connection != null) { connection.Redraw(); }
      }

      RefreshOverlay();
    }

    public void RefreshOverlay()
    {
      if (!TryGetOverlayAnnotationLayer(out var layer))
      {
        UpdateOverlayVisualState(false);
        return;
      }

      EnsureOverlayGraphic(layer);
      _overlayRectTransform.SetAsFirstSibling();
      UpdateOverlayVisualState(true);
      _overlayGraphic.Refresh();
    }

    protected override ConnectionAnnotation InstantiateChild(bool isActive = true)
    {
      var annotation = base.InstantiateChild(isActive);
      annotation.SetColor(_color);
      annotation.SetLineWidth(_lineWidth);
      return annotation;
    }

    private void ApplyColor(Color color)
    {
      foreach (var line in children)
      {
        if (line != null) { line.SetColor(color); }
      }
    }

    private void ApplyLineWidth(float lineWidth)
    {
      foreach (var line in children)
      {
        if (line != null) { line.SetLineWidth(lineWidth); }
      }
    }

    private void EnsureOverlayGraphic(RectTransform layer)
    {
      if (_overlayGraphic == null)
      {
        GameObject overlayObject = new GameObject("Overlay Connections", typeof(RectTransform), typeof(CanvasRenderer), typeof(ConnectionListOverlayGraphic))
        {
            layer = layer.gameObject.layer
        };

        _overlayRectTransform = overlayObject.GetComponent<RectTransform>();
        
        _overlayGraphic = overlayObject.GetComponent<ConnectionListOverlayGraphic>();
        _overlayGraphic.raycastTarget = false;
      }

      if (_overlayRectTransform.parent != layer)
      {
        _overlayRectTransform.SetParent(layer, false);
      }

      _overlayRectTransform.anchorMin = Vector2.zero;
      _overlayRectTransform.anchorMax = Vector2.one;
      _overlayRectTransform.offsetMin = Vector2.zero;
      _overlayRectTransform.offsetMax = Vector2.zero;
      _overlayRectTransform.pivot = new Vector2(0.5f, 0.5f);

      _overlayGraphic.Bind(this);
    }

    private void UpdateOverlayVisualState(bool isOverlay)
    {
      if (_overlayRectTransform != null)
      {
        _overlayRectTransform.gameObject.SetActive(isOverlay && isActiveInHierarchy);
      }
    }
  }
}
