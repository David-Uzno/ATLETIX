using UnityEngine;

public class MaterialMove : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Renderer _renderer;
    [SerializeField] private EnemySpawner _enemySpawner;

    [Header("Movement")]
    [SerializeField] private Vector2 _scrollDirection = new(0f, 1f);
    [SerializeField, Range(0.1f, 3f)] private float _visualTuning = 1f;

    private Vector2 _offset;
    private Material _material;

    private void Awake()
    {
        if (_renderer == null)
        {
            _renderer = GetComponent<Renderer>();
        }

        if (_renderer == null)
        {
            _renderer = GetComponentInChildren<Renderer>();
        }

        _material = _renderer != null ? _renderer.sharedMaterial ?? _renderer.material : null;
    }

    private void Start()
    {
        if (_enemySpawner == null)
        {
            _enemySpawner = FindFirstObjectByType<EnemySpawner>();
        }

        if (_material != null)
        {
            _offset = _material.mainTextureOffset;
        }
    }

    private void Update()
    {
        if (_renderer == null || _material == null)
        {
            return;
        }

        float moveSpeed = GetCurrentMoveSpeed();
        if (moveSpeed <= 0f)
        {
            return;
        }

        float uvScrollSpeed = GetAutoUvScrollSpeed(moveSpeed);
        Vector2 direction = _scrollDirection.normalized;

        _offset += direction * (uvScrollSpeed * Time.deltaTime * _visualTuning);
        _material.mainTextureOffset = _offset;
    }

    private float GetAutoUvScrollSpeed(float moveSpeed)
    {
        float repeatDistance = GetRepeatDistanceAlongScrollDirection();
        return moveSpeed / Mathf.Max(0.01f, repeatDistance);
    }

    private float GetRepeatDistanceAlongScrollDirection()
    {
        if (_renderer == null || _material == null)
        {
            return 1f;
        }

        Vector2 textureScale = _material.mainTextureScale;
        float scaleAlongDirection = Mathf.Abs(_scrollDirection.x) > Mathf.Abs(_scrollDirection.y)
            ? Mathf.Abs(textureScale.x)
            : Mathf.Abs(textureScale.y);

        if (scaleAlongDirection <= 0.0001f)
        {
            scaleAlongDirection = 1f;
        }

        float worldDistance = Mathf.Abs(_scrollDirection.x) > Mathf.Abs(_scrollDirection.y)
            ? _renderer.bounds.size.x
            : _renderer.bounds.size.z;

        return worldDistance / scaleAlongDirection;
    }

    private float GetCurrentMoveSpeed()
    {
        if (_enemySpawner == null)
        {
            _enemySpawner = FindFirstObjectByType<EnemySpawner>();
        }

        return _enemySpawner != null ? _enemySpawner.GetCurrentMoveSpeed() : 0f;
    }
}
