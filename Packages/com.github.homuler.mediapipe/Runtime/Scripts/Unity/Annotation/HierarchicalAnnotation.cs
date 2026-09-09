// MODIFICADO RESPECTO AL CÓDIGO ORIGINAL

// Copyright (c) 2021 homuler
//
// Use of this source code is governed by an MIT-style
// license that can be found in the LICENSE file or at
// https://opensource.org/licenses/MIT.

using UnityEngine;
using UnityEngine.UI;

namespace Mediapipe.Unity
{
  public interface IHierachicalAnnotation
  {
    IHierachicalAnnotation root { get; }
    Transform transform { get; }
    RectTransform GetAnnotationLayer();
    UnityEngine.Rect GetScreenRect();
  }

  public abstract class HierarchicalAnnotation : MonoBehaviour, IHierachicalAnnotation
  {
    private IHierachicalAnnotation _root;
    public IHierachicalAnnotation root
    {
      get
      {
        if (_root == null)
        {
          GameObject parentObj = transform.parent == null ? null : transform.parent.gameObject;
          IHierachicalAnnotation parent;
          _root = (parentObj != null && parentObj.TryGetComponent<IHierachicalAnnotation>(out parent)) ? parent.root : this;
        }
        return _root;
      }
      protected set => _root = value;
    }

    public RectTransform GetAnnotationLayer()
    {
      Transform current = root != null ? root.transform : transform;
      while (current != null)
      {
        RawImage rawImage;
        if (current.TryGetComponent<RawImage>(out rawImage))
        {
          return rawImage.rectTransform;
        }

        RectTransform rectTransform;
        if (current.TryGetComponent<RectTransform>(out rectTransform) && current.parent != null)
        {
          return rectTransform;
        }

        current = current.parent;
      }

      Canvas canvas = GetComponentInParent<Canvas>();
      return canvas != null ? canvas.GetComponent<RectTransform>() : null;
    }

    public UnityEngine.Rect GetScreenRect()
    {
      RectTransform layer = GetAnnotationLayer();
      if (layer == null)
      {
        return new UnityEngine.Rect(0, 0, Screen.width, Screen.height);
      }
      return layer.rect;
    }

    protected bool TryGetOverlayAnnotationLayer(out RectTransform layer)
    {
      layer = null;

      Canvas canvas = GetComponentInParent<Canvas>();
      if (canvas == null || canvas.renderMode != RenderMode.ScreenSpaceOverlay)
      {
        return false;
      }

      layer = GetAnnotationLayer();
      return layer != null;
    }

    public bool isActive => gameObject.activeSelf;
    public bool isActiveInHierarchy => gameObject.activeInHierarchy;

    public void SetActive(bool isActive)
    {
      if (this.isActive != isActive)
      {
        gameObject.SetActive(isActive);
      }
    }

    /// <summary>
    ///   Prepare to annotate <paramref name="target" />.
    ///   If <paramref name="target" /> is not null, it activates itself.
    /// </summary>
    /// <return>
    ///   If it is activated and <paramref name="target" /> can be drawn.
    ///   In effect, it returns if <paramref name="target" /> is null or not.
    /// </return>
    /// <param name="target">Data to be annotated</param>
    protected bool ActivateFor<T>(T target)
    {
      if (target == null)
      {
        SetActive(false);
        return false;
      }
      SetActive(true);
      return true;
    }

    public virtual bool isMirrored { get; set; }
    public virtual RotationAngle rotationAngle { get; set; } = RotationAngle.Rotation0;

    protected TAnnotation InstantiateChild<TAnnotation>(GameObject prefab) where TAnnotation : HierarchicalAnnotation
    {
      TAnnotation annotation = Instantiate(prefab, transform).GetComponent<TAnnotation>();
      annotation.isMirrored = isMirrored;
      annotation.rotationAngle = rotationAngle;
      return annotation;
    }

    protected TAnnotation InstantiateChild<TAnnotation>(string name = "Game Object") where TAnnotation : HierarchicalAnnotation
    {
      GameObject gameObject = new GameObject(name);
      gameObject.transform.SetParent(transform);

      return gameObject.AddComponent<TAnnotation>();
    }
  }
}
