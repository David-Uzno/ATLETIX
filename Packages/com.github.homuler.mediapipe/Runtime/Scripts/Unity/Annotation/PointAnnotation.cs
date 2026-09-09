// MODIFICADO RESPECTO AL CÓDIGO ORIGINAL

// Copyright (c) 2021 homuler
//
// Use of this source code is governed by an MIT-style
// license that can be found in the LICENSE file or at
// https://opensource.org/licenses/MIT.

using Mediapipe.Unity.CoordinateSystem;
using UnityEngine;
using UIImage = UnityEngine.UI.Image;

using mplt = Mediapipe.LocationData.Types;
using mptcc = Mediapipe.Tasks.Components.Containers;

namespace Mediapipe.Unity
{
#pragma warning disable IDE0065
  using Color = UnityEngine.Color;
#pragma warning restore IDE0065

  public class PointAnnotation : HierarchicalAnnotation
  {
    [SerializeField] private Color _color = Color.green;
    [SerializeField] private float _radius = 15.0f;

    private static Sprite _overlaySprite;

    private RectTransform _overlayPoint;
    private UIImage _overlayImage;

    public Color color => _color;
    public float radius => _radius;
    public Vector2 screenPosition => new Vector2(transform.localPosition.x, transform.localPosition.y);

    private void OnEnable()
    {
      UpdateOverlayVisualState();
      ApplyColor(_color);
      ApplyRadius(_radius);
    }

    private void OnDisable()
    {
      if (_overlayPoint != null)
      {
        _overlayPoint.sizeDelta = Vector2.zero;
      }
      UpdateOverlayVisualState(false);
    }

    private void OnDestroy()
    {
      if (_overlayPoint != null)
      {
        Destroy(_overlayPoint.gameObject);
        _overlayPoint = null;
        _overlayImage = null;
      }
    }

    public void SetColor(Color color)
    {
      _color = color;
      ApplyColor(_color);
    }

    public void SetRadius(float radius)
    {
      _radius = radius;
      ApplyRadius(_radius);
    }

    public void Draw(Vector3 position)
    {
      SetActive(true); // Vector3 is not nullable
      transform.localPosition = position;

      RectTransform layer;
      if (TryGetOverlayAnnotationLayer(out layer))
      {
        if (!IsManagedByPointListOverlay())
        {
          EnsureOverlayPoint(layer);
          _overlayPoint.anchoredPosition = Vector2.zero;
          _overlayPoint.SetAsLastSibling();
        }
        UpdateOverlayVisualState(true);
      }
      else
      {
        UpdateOverlayVisualState(false);
      }

      ApplyColor(_color);
      ApplyRadius(_radius);
    }

    public void Draw(Landmark target, Vector3 scale, bool visualizeZ = true)
    {
      if (ActivateFor(target))
      {
        Vector3 position = GetScreenRect().GetPoint(target, scale, rotationAngle, isMirrored);
        if (!visualizeZ)
        {
          position.z = 0.0f;
        }
        Draw(position);
      }
    }

    public void Draw(NormalizedLandmark target, bool visualizeZ = true)
    {
      if (ActivateFor(target))
      {
        Vector3 position = GetScreenRect().GetPoint(target, rotationAngle, isMirrored);
        if (!visualizeZ)
        {
          position.z = 0.0f;
        }
        Draw(position);
      }
    }

    public void Draw(in mptcc.NormalizedLandmark target, bool visualizeZ = true)
    {
      if (ActivateFor(target))
      {
        Vector3 position = GetScreenRect().GetPoint(in target, rotationAngle, isMirrored);
        if (!visualizeZ)
        {
          position.z = 0.0f;
        }
        Draw(position);
      }
    }

    public void Draw(mplt.RelativeKeypoint target, float threshold = 0.0f)
    {
      if (ActivateFor(target))
      {
        Draw(GetScreenRect().GetPoint(target, rotationAngle, isMirrored));
        SetColor(GetColor(target.Score, threshold));
      }
    }

    public void Draw(mptcc.NormalizedKeypoint target, float threshold = 0.0f)
    {
      if (ActivateFor(target))
      {
        Draw(GetScreenRect().GetPoint(target, rotationAngle, isMirrored));
        SetColor(GetColor(target.score ?? 1.0f, threshold));
      }
    }

    private void ApplyColor(Color color)
    {
      Renderer renderer = GetComponent<Renderer>();
      if (renderer != null)
      {
        renderer.material.color = color;
      }

      if (_overlayImage != null)
      {
        _overlayImage.color = color;
      }
    }

    private void ApplyRadius(float radius)
    {
      if (!gameObject.activeSelf)
      {
        return;
      }

      RectTransform layer;
      if (TryGetOverlayAnnotationLayer(out layer) && !IsManagedByPointListOverlay())
      {
        EnsureOverlayPoint(layer);
        _overlayPoint.sizeDelta = radius * Vector2.one;
      }
      else
      {
        transform.localScale = radius * Vector3.one;
      }
    }

    private void EnsureOverlayPoint(RectTransform layer)
    {
      if (!gameObject.activeSelf)
      {
        return;
      }

      if (_overlayPoint != null)
      {
        if (_overlayPoint.parent != transform)
        {
          _overlayPoint.SetParent(transform, false);
          _overlayPoint.SetAsLastSibling();
        }
        return;
      }

      GameObject overlayObject = new GameObject("Overlay Point")
      {
          layer = layer.gameObject.layer
      };
      overlayObject.transform.SetParent(transform, false);
      overlayObject.transform.SetAsLastSibling();

      _overlayPoint = overlayObject.AddComponent<RectTransform>();
      _overlayPoint.anchorMin = new Vector2(0.5f, 0.5f);
      _overlayPoint.anchorMax = new Vector2(0.5f, 0.5f);
      _overlayPoint.pivot = new Vector2(0.5f, 0.5f);
      _overlayPoint.localPosition = Vector3.zero;

      _overlayImage = overlayObject.AddComponent<UIImage>();
      _overlayImage.raycastTarget = false;
      _overlayImage.sprite = GetOverlaySprite();
      _overlayImage.color = _color;
      _overlayPoint.SetAsLastSibling();
    }

    private void UpdateOverlayVisualState()
    {
      UpdateOverlayVisualState(TryGetOverlayAnnotationLayer(out _));
    }

    private void UpdateOverlayVisualState(bool isOverlay)
    {
      var renderer = GetComponent<Renderer>();
      if (renderer != null)
      {
        renderer.enabled = !isOverlay;
      }

      if (_overlayPoint != null)
      {
        _overlayPoint.gameObject.SetActive(isOverlay && !IsManagedByPointListOverlay() && isActiveInHierarchy);
      }
    }

    private bool IsManagedByPointListOverlay()
    {
      return GetComponentInParent<PointListAnnotation>() != null;
    }

    private static Sprite GetOverlaySprite()
    {
      if (_overlaySprite != null)
      {
        return _overlaySprite;
      }

      const int size = 32;
      Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
      float center = (size - 1) * 0.5f;
      float radius = center;
      Color32[] pixels = new Color32[size * size];

      for (int y = 0; y < size; y++)
      {
        for (int x = 0; x < size; x++)
        {
          float offsetX = x - center;
          float offsetY = y - center;
          byte alpha = (offsetX * offsetX) + (offsetY * offsetY) <= radius * radius ? (byte)255 : (byte)0;
          pixels[(y * size) + x] = new Color32(255, 255, 255, alpha);
        }
      }

      texture.SetPixels32(pixels);
      texture.Apply();
      _overlaySprite = Sprite.Create(texture, new UnityEngine.Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
      return _overlaySprite;
    }

    private Color GetColor(float score, float threshold)
    {
      float t = (score - threshold) / (1 - threshold);
      float h = Mathf.Lerp(90, 0, t) / 360; // from yellow-green to red
      return Color.HSVToRGB(h, 1, 1);
    }
  }
}
