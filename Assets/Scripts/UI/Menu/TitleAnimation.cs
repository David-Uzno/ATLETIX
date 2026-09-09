using UnityEngine;
using TMPro;

public class TitleAnimation : MonoBehaviour
{
    private enum Phase
    {
        Entry,
        SettleToStatic,
        StaticHold,
        Reactivation,
        SettleToNeutral
    }

    [Header("Movimiento Base")]
    [Tooltip("Cuánto se mueve verticalmente el título en reposo.")]
    [SerializeField] private float _floatAmplitude = 1.25f;
    [Tooltip("Velocidad del movimiento vertical base del título.")]
    [SerializeField] private float _floatSpeed = 0.75f;
    [Tooltip("Inclinación máxima del logo al moverse.")]
    [SerializeField] private float _maxTilt = 0.5f;
    [Tooltip("Velocidad de la inclinación del logo.")]
    [SerializeField] private float _tiltSpeed = 0.5f;
    [Tooltip("Amplitud del pulso de escala.")]
    [SerializeField] private float _scalePulseAmplitude = 0.08f;

    [Header("Entrada Inicial")]
    [Tooltip("Tiempo total de la animación inicial de entrada.")]
    [SerializeField] private float _enterDuration = 1f;
    [Tooltip("Curva de suavizado para la entrada inicial.")]
    [SerializeField] private AnimationCurve _enterCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    [Tooltip("Escala inicial con la que aparece el título.")]
    [SerializeField] private Vector3 _startScale = new(0.7f, 0.7f, 1f);
    [Tooltip("Velocidad del pulso de escala del título.")]
    [SerializeField] private float _scalePulseSpeed = 0.5f;

    [Header("Transición a Estático")]
    [Tooltip("Duración del suavizado para detener el título.")]
    [SerializeField] private float _settleDuration = 0.75f;
    [Tooltip("Curva de desaceleración para la transición a estático.")]
    [SerializeField] private AnimationCurve _settleCurve = new(
        new Keyframe(0f, 0f, 0f, 3.2f),
        new Keyframe(1f, 1f, 0f, 0f));
    [Tooltip("Tiempo que el título queda inmóvil antes de volver a animarse.")]
    [SerializeField] private float _staticPauseDuration = 5f;

    [Header("Reactivación")]
    [Tooltip("Tiempo total del efecto de reactivación.")]
    [SerializeField] private float _reactivationDuration = 2f;
    [Tooltip("Curva de suavizado de la reactivación.")]
    [SerializeField] private AnimationCurve _reactivationCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    [Tooltip("Amplitud del movimiento vertical en la reactivación.")]
    [SerializeField] private float _reactivationFloatAmplitude = 2f;
    [Tooltip("Velocidad del movimiento vertical durante la reactivación.")]
    [SerializeField] private float _reactivationFloatSpeed = 1.75f;
    [Tooltip("Inclinación máxima durante la reactivación.")]
    [SerializeField] private float _reactivationTiltAmplitude = 0.5f;
    [Tooltip("Velocidad de la inclinación durante la reactivación.")]
    [SerializeField] private float _reactivationTiltSpeed = 0.465f;
    [Tooltip("Mínimo de reducción de escala durante la reactivación.")]
    [SerializeField] private float _reactivationScaleMin = 0.95f;
    [Tooltip("Máximo de expansión de escala durante la reactivación.")]
    [SerializeField] private float _reactivationScaleMax = 1.05f;
    [Tooltip("Velocidad del pulso de escala durante la reactivación.")]
    [SerializeField] private float _reactivationScaleSpeed = 2.5f;

    private RectTransform _rectTransform;
    private TMP_Text _titleText;
    private CanvasGroup _canvasGroup;
    private Vector2 _neutralAnchoredPosition;
    private Vector3 _neutralScale;
    private Vector3 _neutralRotation;
    private Phase _phase;
    private float _phaseTimer;
    private Vector2 _transitionFromPosition;
    private Vector3 _transitionFromScale;
    private Vector3 _transitionFromRotation;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _titleText = GetComponent<TMP_Text>();
        _canvasGroup = GetComponent<CanvasGroup>();

        if (_rectTransform != null)
        {
            _neutralAnchoredPosition = _rectTransform.anchoredPosition;
            _neutralScale = _rectTransform.localScale;
            _neutralRotation = _rectTransform.localEulerAngles;
        }
        else
        {
            _neutralScale = transform.localScale;
            _neutralRotation = transform.localEulerAngles;
        }
    }

    private void OnEnable()
    {
        ResetAnimation();
    }

    private void ResetAnimation()
    {
        _phase = Phase.Entry;
        _phaseTimer = 0f;

        if (_rectTransform != null)
        {
            _rectTransform.localScale = _startScale;
            _rectTransform.anchoredPosition = _neutralAnchoredPosition;
            _rectTransform.localEulerAngles = Vector3.zero;
        }

        if (_canvasGroup != null)
        {
            _canvasGroup.alpha = 0f;
        }

        if (_titleText != null)
        {
            Color color = _titleText.color;
            color.a = 0f;
            _titleText.color = color;
        }
    }

    private void Update()
    {
        if (_rectTransform == null)
        {
            return;
        }

        _phaseTimer += Time.deltaTime;

        switch (_phase)
        {
            case Phase.Entry:
                UpdateEntry();
                break;

            case Phase.SettleToStatic:
                UpdateSettleToStatic();
                break;

            case Phase.StaticHold:
                UpdateStaticHold();
                break;

            case Phase.Reactivation:
                UpdateReactivation();
                break;

            case Phase.SettleToNeutral:
                UpdateSettleToNeutral();
                break;
        }
    }

    private void UpdateEntry()
    {
        float t = Mathf.Clamp01(_phaseTimer / _enterDuration);
        float eased = _enterCurve.Evaluate(t);

        float bobY = Mathf.Sin(_phaseTimer * _floatSpeed) * _floatAmplitude * (1f - t * 0.45f);
        float tilt = Mathf.Sin(_phaseTimer * _tiltSpeed) * _maxTilt * (1f - t * 0.35f);
        float pulse = 1f + Mathf.Sin(_phaseTimer * _scalePulseSpeed) * _scalePulseAmplitude;

        Vector3 targetScale = Vector3.Lerp(_startScale, _neutralScale, eased) * pulse;
        Vector2 targetPosition = _neutralAnchoredPosition + new Vector2(0f, bobY);
        Vector3 targetRotation = new(0f, 0f, tilt);
        float targetAlpha = Mathf.Lerp(0f, 1f, eased);

        ApplyVisual(targetScale, targetPosition, targetRotation, targetAlpha);

        if (t >= 1f)
        {
            _transitionFromScale = targetScale;
            _transitionFromPosition = targetPosition;
            _transitionFromRotation = targetRotation;
            _phase = Phase.SettleToStatic;
            _phaseTimer = 0f;
        }
    }

    private void UpdateSettleToStatic()
    {
        float t = Mathf.Clamp01(_phaseTimer / _settleDuration);
        float eased = _settleCurve.Evaluate(t);

        Vector3 targetScale = Vector3.Lerp(_transitionFromScale, _neutralScale, eased);
        Vector2 targetPosition = Vector2.Lerp(_transitionFromPosition, _neutralAnchoredPosition, eased);
        Vector3 targetRotation = Vector3.Lerp(_transitionFromRotation, _neutralRotation, eased);

        ApplyVisual(targetScale, targetPosition, targetRotation, 1f);

        if (t >= 1f)
        {
            ApplyVisual(_neutralScale, _neutralAnchoredPosition, _neutralRotation, 1f);
            _phase = Phase.StaticHold;
            _phaseTimer = 0f;
        }
    }

    private void UpdateStaticHold()
    {
        ApplyVisual(_neutralScale, _neutralAnchoredPosition, _neutralRotation, 1f);

        if (_phaseTimer >= _staticPauseDuration)
        {
            _phase = Phase.Reactivation;
            _phaseTimer = 0f;
        }
    }

    private void UpdateReactivation()
    {
        float t = Mathf.Clamp01(_phaseTimer / _reactivationDuration);
        float eased = _reactivationCurve.Evaluate(t);

        float pulseAmount = Mathf.Lerp(_reactivationScaleMin, _reactivationScaleMax, (Mathf.Sin(_phaseTimer * _reactivationScaleSpeed) + 1f) * 0.5f);
        float bobY = Mathf.Sin(_phaseTimer * _reactivationFloatSpeed) * _reactivationFloatAmplitude;
        float tilt = Mathf.Sin(_phaseTimer * _reactivationTiltSpeed) * _reactivationTiltAmplitude;

        Vector3 targetScale = _neutralScale * pulseAmount;
        Vector2 targetPosition = _neutralAnchoredPosition + new Vector2(0f, bobY);
        Vector3 targetRotation = new(0f, 0f, tilt);

        ApplyVisual(targetScale, targetPosition, targetRotation, 1f);

        if (t >= 1f)
        {
            _transitionFromScale = targetScale;
            _transitionFromPosition = targetPosition;
            _transitionFromRotation = targetRotation;
            _phase = Phase.SettleToNeutral;
            _phaseTimer = 0f;
        }
    }

    private void UpdateSettleToNeutral()
    {
        float t = Mathf.Clamp01(_phaseTimer / _settleDuration);
        float eased = _settleCurve.Evaluate(t);

        Vector3 targetScale = Vector3.Lerp(_transitionFromScale, _neutralScale, eased);
        Vector2 targetPosition = Vector2.Lerp(_transitionFromPosition, _neutralAnchoredPosition, eased);
        Vector3 targetRotation = Vector3.Lerp(_transitionFromRotation, _neutralRotation, eased);

        ApplyVisual(targetScale, targetPosition, targetRotation, 1f);

        if (t >= 1f)
        {
            ApplyVisual(_neutralScale, _neutralAnchoredPosition, _neutralRotation, 1f);
            _phase = Phase.StaticHold;
            _phaseTimer = 0f;
        }
    }

    private void ApplyVisual(Vector3 scale, Vector2 anchoredPosition, Vector3 rotation, float alpha)
    {
        _rectTransform.localScale = scale;
        _rectTransform.anchoredPosition = anchoredPosition;
        _rectTransform.localEulerAngles = rotation;

        if (_canvasGroup != null)
        {
            _canvasGroup.alpha = alpha;
        }

        if (_titleText != null)
        {
            Color color = _titleText.color;
            color.a = alpha;
            _titleText.color = color;
        }
    }
}

