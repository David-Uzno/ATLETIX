using UnityEngine;

public class SkyboxMove : MonoBehaviour
{
    [SerializeField] private float _rotationSpeed = 0.0015f;

    private float _currentRotation;
    private Material _originalSkyboxMaterial;
    private Material _runtimeSkyboxMaterial;

    private void Start()
    {
        ApplyRuntimeSkybox();
    }

    private void OnDisable()
    {
        RestoreOriginalSkybox();
    }

    private void OnDestroy()
    {
        RestoreOriginalSkybox();
    }

    private void Update()
    {
        if (!Application.isPlaying || RenderSettings.skybox == null || _runtimeSkyboxMaterial == null)
        {
            return;
        }

        if (!_runtimeSkyboxMaterial.HasProperty("_Rotation"))
        {
            return;
        }

        float moveSpeed = Mathf.Max(0f, _rotationSpeed);
        if (moveSpeed <= 0f)
        {
            return;
        }

        float rotationSpeed = moveSpeed * 360f * Time.unscaledDeltaTime;
        _currentRotation += rotationSpeed;

        while (_currentRotation >= 360f)
        {
            _currentRotation -= 360f;
        }

        while (_currentRotation < 0f)
        {
            _currentRotation += 360f;
        }

        _runtimeSkyboxMaterial.SetFloat("_Rotation", _currentRotation);
    }

    private void ApplyRuntimeSkybox()
    {
        if (RenderSettings.skybox == null)
        {
            return;
        }

        _originalSkyboxMaterial = RenderSettings.skybox;
        _runtimeSkyboxMaterial = new Material(_originalSkyboxMaterial)
        {
            name = _originalSkyboxMaterial.name + " (Runtime)"
        };
        _currentRotation = _runtimeSkyboxMaterial.GetFloat("_Rotation");
        RenderSettings.skybox = _runtimeSkyboxMaterial;
    }

    private void RestoreOriginalSkybox()
    {
        if (_runtimeSkyboxMaterial != null)
        {
            if (RenderSettings.skybox == _runtimeSkyboxMaterial)
            {
                RenderSettings.skybox = _originalSkyboxMaterial;
            }

            Destroy(_runtimeSkyboxMaterial);
            _runtimeSkyboxMaterial = null;
        }

        _originalSkyboxMaterial = null;
    }

}
