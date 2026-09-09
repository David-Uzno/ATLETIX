using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PrivacyNotice : MonoBehaviour
{
    private static byte _sceneLoadsDetected;
    private static int _lastCountedSceneHandle = -1;
    private static bool _sceneTrackingInitialized;

    [SerializeField] private GameObject _privacyNotice;
    [SerializeField] private GameObject _menu;

    [Header("Animación")]
    [SerializeField] private Image _fadeImage;
    [SerializeField] private float _fadeDuration = 0.5f;

    private IDisposable _buttonPressListener;
    private bool _isTransitioning;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSceneTracking()
    {
        _sceneLoadsDetected = 0;
        _lastCountedSceneHandle = -1;
        _sceneTrackingInitialized = false;
        SceneManager.sceneLoaded -= HandleGlobalSceneLoaded;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void InitializeSceneTracking()
    {
        if (_sceneTrackingInitialized) return;

        SceneManager.sceneLoaded += HandleGlobalSceneLoaded;
        _sceneTrackingInitialized = true;
    }

    private void Awake()
    {
        InitializeSceneTracking();
        CountSceneIfNeeded(SceneManager.GetActiveScene());
        EvaluateSceneLoadState();
    }

    private void OnEnable()
    {
        EvaluateSceneLoadState();
    }

    private void OnDisable()
    {
        _buttonPressListener?.Dispose();
        _buttonPressListener = null;
    }

    private void HandleAnyButtonPress(InputControl control)
    {
        if (_isTransitioning) return;

        _isTransitioning = true;
        StartCoroutine(FadeAndTogglePanels());
    }

    private static void HandleGlobalSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        CountSceneIfNeeded(scene);
    }

    private static void CountSceneIfNeeded(Scene scene)
    {
        if (!scene.IsValid()) return;
        if (_lastCountedSceneHandle == scene.handle) return;

        _lastCountedSceneHandle = scene.handle;

        if (_sceneLoadsDetected < byte.MaxValue) _sceneLoadsDetected++;
    }

    private void EvaluateSceneLoadState()
    {
        if (_sceneLoadsDetected >= 2)
        {
            SkipPrivacyNotice();
            return;
        }

        if (_buttonPressListener == null && isActiveAndEnabled)
        {
            _buttonPressListener = InputSystem.onAnyButtonPress.Call(HandleAnyButtonPress);
            _isTransitioning = false;
        }
    }

    private void SkipPrivacyNotice()
    {
        _isTransitioning = false;
        _buttonPressListener?.Dispose();
        _buttonPressListener = null;

        _privacyNotice.SetActive(false);
        _menu.SetActive(true);
    }

    public void TogglePanels()
    {
        _privacyNotice.SetActive(false);
        _menu.SetActive(true);
    }

    private IEnumerator FadeAndTogglePanels()
    {
        if (_fadeImage != null)
        {
            Color color = _fadeImage.color;
            float startV = GetValueFromColor(color);

            if (_fadeDuration <= 0f)
            {
                SetValueOnColor(ref color, 0f);
                _fadeImage.color = color;
            }
            else
            {
                float elapsed = 0f;

                while (elapsed < _fadeDuration)
                {
                    elapsed += Time.unscaledDeltaTime;
                    float normalizedTime = Mathf.Clamp01(elapsed / _fadeDuration);
                    float currentV = Mathf.Lerp(startV, 0f, normalizedTime);
                    SetValueOnColor(ref color, currentV);
                    _fadeImage.color = color;
                    yield return null;
                }

                SetValueOnColor(ref color, 0f);
                _fadeImage.color = color;
            }
        }

        TogglePanels();
    }

    private static float GetValueFromColor(Color color)
    {
        Color.RGBToHSV(color, out _, out _, out float value);
        return value;
    }

    private static void SetValueOnColor(ref Color color, float value)
    {
        Color.RGBToHSV(color, out float hue, out float saturation, out _);
        color = Color.HSVToRGB(hue, saturation, value);
        color.a = 1f;
    }
}
