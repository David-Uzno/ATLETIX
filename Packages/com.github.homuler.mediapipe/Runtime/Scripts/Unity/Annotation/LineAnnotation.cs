// MODIFICADO RESPECTO AL CÓDIGO ORIGINAL

// Copyright (c) 2021 homuler
//
// Use of this source code is governed by an MIT-style
// license that can be found in the LICENSE file or at
// https://opensource.org/licenses/MIT.

using UnityEngine;
using UIImage = UnityEngine.UI.Image;

namespace Mediapipe.Unity
{
#pragma warning disable IDE0065
  using Color = UnityEngine.Color;
#pragma warning restore IDE0065

  public class LineAnnotation : HierarchicalAnnotation
  {
    [SerializeField] private LineRenderer _lineRenderer;
    [SerializeField] private Color _color = Color.green;
    [SerializeField, Range(0, 1)] private float _lineWidth = 1.0f;

    private static Sprite _overlaySprite;

    private RectTransform _overlayLine;
    private UIImage _overlayImage;

    public Color color => _color;
    public float lineWidth => _lineWidth;

    private void OnEnable()
    {
      UpdateOverlayVisualState();
      ApplyColor(_color);
      ApplyLineWidth(_lineWidth);
    }

    private void OnDisable()
    {
      if (_overlayLine != null)
      {
        _overlayLine.sizeDelta = new Vector2(_overlayLine.sizeDelta.x, 0.0f);
      }
      UpdateOverlayVisualState(false);
    }

    private void OnDestroy()
    {
      if (_overlayLine != null)
      {
        Destroy(_overlayLine.gameObject);
        _overlayLine = null;
        _overlayImage = null;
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

    public void SetColor(Color color)
    {
      _color = color;
      ApplyColor(_color);
    }

    public void SetLineWidth(float lineWidth)
    {
      _lineWidth = lineWidth;
      ApplyLineWidth(_lineWidth);
    }

    public void Draw(Vector3 a, Vector3 b)
    {
      if (TryGetOverlayAnnotationLayer(out var layer))
      {
        if (!IsManagedByConnectionListOverlay())
        {
          EnsureOverlayLine(layer);
          UpdateOverlayLine(a, b);
        }
        UpdateOverlayVisualState(true);
      }
      else
      {
        UpdateOverlayVisualState(false);
        SetUseWorldSpace(false);
        _lineRenderer.SetPositions(new Vector3[] { a, b });
      }

      ApplyColor(_color);
      ApplyLineWidth(_lineWidth);
    }

    public void Draw(GameObject a, GameObject b)
    {
      Draw(a.transform.localPosition, b.transform.localPosition);
    }

    public void ApplyColor(Color color)
    {
      if (_lineRenderer != null)
      {
        _lineRenderer.startColor = color;
        _lineRenderer.endColor = color;
      }

      if (_overlayImage != null)
      {
        _overlayImage.color = color;
      }
    }

    private void ApplyLineWidth(float lineWidth)
    {
      if (!gameObject.activeSelf)
      {
        return;
      }

      var visibleWidth = Mathf.Max(1.0f, lineWidth * 10.0f);

      if (TryGetOverlayAnnotationLayer(out var layer) && !IsManagedByConnectionListOverlay())
      {
        EnsureOverlayLine(layer);
        _overlayLine.sizeDelta = new Vector2(_overlayLine.sizeDelta.x, visibleWidth);
      }
      else if (_lineRenderer != null)
      {
        _lineRenderer.startWidth = lineWidth;
        _lineRenderer.endWidth = lineWidth;
      }
    }

    private void EnsureOverlayLine(RectTransform layer)
    {
      if (!gameObject.activeSelf)
      {
        return;
      }

      if (_overlayLine != null)
      {
        if (_overlayLine.parent != transform)
        {
          _overlayLine.SetParent(transform, false);
          _overlayLine.SetAsFirstSibling();
        }
        return;
      }

      GameObject overlayObject = new GameObject("Overlay Line")
      {
          layer = layer.gameObject.layer
      };
      overlayObject.transform.SetParent(transform, false);
      overlayObject.transform.SetAsFirstSibling();

      _overlayLine = overlayObject.AddComponent<RectTransform>();
      _overlayLine.anchorMin = new Vector2(0.5f, 0.5f);
      _overlayLine.anchorMax = new Vector2(0.5f, 0.5f);
      _overlayLine.pivot = new Vector2(0.5f, 0.5f);
      _overlayLine.localPosition = Vector3.zero;

      _overlayImage = overlayObject.AddComponent<UIImage>();
      _overlayImage.raycastTarget = false;
      _overlayImage.sprite = GetOverlaySprite();
      _overlayImage.color = _color;
      _overlayLine.SetAsFirstSibling();
    }

    private void UpdateOverlayLine(Vector3 a, Vector3 b)
    {
      if (_overlayLine == null)
      {
        return;
      }

      Vector2 delta = new Vector2(b.x - a.x, b.y - a.y);
      float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
      Vector2 position = new Vector2((a.x + b.x) * 0.5f, (a.y + b.y) * 0.5f);

      _overlayLine.localPosition = new Vector3(position.x, position.y, 0.0f);
      _overlayLine.sizeDelta = new Vector2(delta.magnitude, _overlayLine.sizeDelta.y);
      _overlayLine.localRotation = Quaternion.Euler(0.0f, 0.0f, angle);
      _overlayLine.SetAsFirstSibling();
    }

    private void UpdateOverlayVisualState()
    {
      bool hasOverlayLayer = TryGetOverlayAnnotationLayer(out _);
      UpdateOverlayVisualState(hasOverlayLayer);
    }

    private void UpdateOverlayVisualState(bool isOverlay)
    {
      if (_lineRenderer != null)
      {
        _lineRenderer.enabled = !isOverlay;
      }

      if (_overlayLine != null)
      {
        bool shouldShow = isOverlay && !IsManagedByConnectionListOverlay() && isActiveInHierarchy;
        _overlayLine.gameObject.SetActive(shouldShow);
      }
    }

    private bool IsManagedByConnectionListOverlay()
    {
      return GetComponentInParent<ConnectionListAnnotation>() != null;
    }

    private static Sprite GetOverlaySprite()
    {
      if (_overlaySprite != null)
      {
        return _overlaySprite;
      }

      Texture2D whiteTexture = Texture2D.whiteTexture;
      _overlaySprite = Sprite.Create(whiteTexture, new UnityEngine.Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1.0f);
      return _overlaySprite;
    }

    private void SetUseWorldSpace(bool useWorldSpace)
    {
      if (_lineRenderer != null && _lineRenderer.useWorldSpace != useWorldSpace)
      {
        _lineRenderer.useWorldSpace = useWorldSpace;
      }
    }
  }
}
