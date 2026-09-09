// MODIFICADO RESPECTO AL CÓDIGO ORIGINAL

// Copyright (c) 2021 homuler
//
// Use of this source code is governed by an MIT-style
// license that can be found in the LICENSE file or at
// https://opensource.org/licenses/MIT.

using UnityEngine;

namespace Mediapipe.Unity
{
  public class ConnectionAnnotation : LineAnnotation
  {
    private Connection _currentTarget;

    public bool isEmpty => _currentTarget == null;

    public bool TryGetLocalPositions(out Vector2 startPosition, out Vector2 endPosition)
    {
      if (_currentTarget == null || !_currentTarget.start.isActiveInHierarchy || !_currentTarget.end.isActiveInHierarchy)
      {
        startPosition = default;
        endPosition = default;
        return false;
      }

      Vector3 start = _currentTarget.start.transform.localPosition;
      Vector3 end = _currentTarget.end.transform.localPosition;

      startPosition = new Vector2(start.x, start.y);
      endPosition = new Vector2(end.x, end.y);
      return true;
    }

    public void Draw(Connection target)
    {
      _currentTarget = target;

      if (ActivateFor(_currentTarget))
      {
        Draw(_currentTarget.start.gameObject, _currentTarget.end.gameObject);
      }
    }

    public void Redraw()
    {
      Draw(_currentTarget);
    }

    protected bool ActivateFor(Connection target)
    {
      if (target == null || !target.start.isActiveInHierarchy || !target.end.isActiveInHierarchy)
      {
        SetActive(false);
        return false;
      }
      SetActive(true);
      return true;
    }
  }
}
