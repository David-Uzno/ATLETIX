// MODIFICADO RESPECTO AL CÓDIGO ORIGINAL

// Copyright (c) 2021 homuler
//
// Use of this source code is governed by an MIT-style
// license that can be found in the LICENSE file or at
// https://opensource.org/licenses/MIT.

using System.Collections.Generic;
using UnityEngine;

using mplt = Mediapipe.LocationData.Types;
using mptcc = Mediapipe.Tasks.Components.Containers;

namespace Mediapipe.Unity
{
#pragma warning disable IDE0065
  using Color = UnityEngine.Color;
#pragma warning restore IDE0065

  public class PointListAnnotation : ListAnnotation<PointAnnotation>
  {
    [SerializeField] private Color _color = Color.green;
    [SerializeField] private float _radius = 15.0f;

    public Color color => _color;
    public float radius => _radius;

    private RectTransform _overlayRectTransform;
    private PointListOverlayGraphic _overlayGraphic;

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
        ApplyRadius(_radius);
      }
    }
#endif

    public void SetColor(Color color)
    {
      _color = color;
      ApplyColor(_color);
      RefreshOverlay();
    }

    public void SetRadius(float radius)
    {
      _radius = radius;
      ApplyRadius(_radius);
      RefreshOverlay();
    }

    public void Draw(IReadOnlyList<Vector3> targets)
    {
      if (ActivateFor(targets))
      {
        CallActionForAll(targets, (annotation, target) =>
        {
          if (annotation != null) { annotation.Draw(target); }
        });
        RefreshOverlay();
      }
    }

    public void Draw(IReadOnlyList<Landmark> targets, Vector3 scale, bool visualizeZ = true)
    {
      if (ActivateFor(targets))
      {
        CallActionForAll(targets, (annotation, target) =>
        {
          if (annotation != null) { annotation.Draw(target, scale, visualizeZ); }
        });
        RefreshOverlay();
      }
    }

    public void Draw(LandmarkList targets, Vector3 scale, bool visualizeZ = true)
    {
      Draw(targets.Landmark, scale, visualizeZ);
    }

    public void Draw(IReadOnlyList<NormalizedLandmark> targets, bool visualizeZ = true)
    {
      if (ActivateFor(targets))
      {
        CallActionForAll(targets, (annotation, target) =>
        {
          if (annotation != null) { annotation.Draw(target, visualizeZ); }
        });
        RefreshOverlay();
      }
    }

    public void Draw(NormalizedLandmarkList targets, bool visualizeZ = true)
    {
      Draw(targets.Landmark, visualizeZ);
    }

    public void Draw(IReadOnlyList<mptcc.NormalizedLandmark> targets, bool visualizeZ = true)
    {
      if (ActivateFor(targets))
      {
        CallActionForAll(targets, (annotation, target) =>
        {
          if (annotation != null) { annotation.Draw(in target, visualizeZ); }
        });
        RefreshOverlay();
      }
    }

    public void Draw(mptcc.NormalizedLandmarks targets, bool visualizeZ = true) => Draw(targets.landmarks, visualizeZ);

    public void Draw(IReadOnlyList<mplt.RelativeKeypoint> targets, float threshold = 0.0f)
    {
      if (ActivateFor(targets))
      {
        CallActionForAll(targets, (annotation, target) =>
        {
          if (annotation != null) { annotation.Draw(target, threshold); }
        });
        RefreshOverlay();
      }
    }

    public void Draw(IReadOnlyList<mptcc.NormalizedKeypoint> targets, float threshold = 0.0f)
    {
      if (ActivateFor(targets))
      {
        CallActionForAll(targets, (annotation, target) =>
        {
          if (annotation != null) { annotation.Draw(target, threshold); }
        });
        RefreshOverlay();
      }
    }

    public void RefreshOverlay()
    {
      RectTransform layer;
      if (!TryGetOverlayAnnotationLayer(out layer))
      {
        UpdateOverlayVisualState(false);
        return;
      }

      EnsureOverlayGraphic(layer);
      _overlayRectTransform.SetAsLastSibling();
      UpdateOverlayVisualState(true);
      _overlayGraphic.Refresh();
    }

    protected override PointAnnotation InstantiateChild(bool isActive = true)
    {
      PointAnnotation annotation = base.InstantiateChild(isActive);
      annotation.SetColor(_color);
      annotation.SetRadius(_radius);
      return annotation;
    }

    private void ApplyColor(Color color)
    {
      foreach (var point in children)
      {
        if (point != null) { point.SetColor(color); }
      }
    }

    private void ApplyRadius(float radius)
    {
      foreach (var point in children)
      {
        if (point != null) { point.SetRadius(radius); }
      }
    }

    private void EnsureOverlayGraphic(RectTransform layer)
    {
      if (_overlayGraphic == null)
      {
        GameObject overlayObject = new GameObject("Overlay Points", typeof(RectTransform), typeof(CanvasRenderer), typeof(PointListOverlayGraphic))
        {
            layer = layer.gameObject.layer
        };

        _overlayRectTransform = overlayObject.GetComponent<RectTransform>();

        _overlayGraphic = overlayObject.GetComponent<PointListOverlayGraphic>();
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
