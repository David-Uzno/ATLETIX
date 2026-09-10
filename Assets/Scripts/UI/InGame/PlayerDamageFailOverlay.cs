using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
[RequireComponent(typeof(Animator))]
public class PlayerDamageFailOverlay : MonoBehaviour
{
    [Header("Animation")]
    [SerializeField] private AnimationClip _failClip;
    [SerializeField] private string _stateName = "Fail";
    [SerializeField] private Image _image;
    [SerializeField] private Animator _animator;

    private Coroutine _playRoutine;

    private void Awake()
    {
        if (_image == null)
        {
            _image = GetComponent<Image>();
        }

        if (_animator == null)
        {
            _animator = GetComponent<Animator>();
        }

        if (_animator != null)
        {
            _animator.updateMode = AnimatorUpdateMode.UnscaledTime;
            _animator.enabled = false;
        }

        SetHidden();
    }

    private void OnEnable()
    {
        PlayerLife.LifeLost += HandleLifeLost;
        global::GameOver.RestartGame += HandleRestartGame;
    }

    private void OnDisable()
    {
        PlayerLife.LifeLost -= HandleLifeLost;
        global::GameOver.RestartGame -= HandleRestartGame;
    }

    private void HandleLifeLost(sbyte _, bool __)
    {
        PlayOverlay();
    }

    private void HandleRestartGame()
    {
        ResetOverlay();
    }

    private void PlayOverlay()
    {
        transform.SetAsLastSibling();

        if (_playRoutine != null)
        {
            StopCoroutine(_playRoutine);
        }

        _playRoutine = StartCoroutine(PlayOverlayRoutine());
    }

    private IEnumerator PlayOverlayRoutine()
    {
        if (_animator == null || _failClip == null)
        {
            _playRoutine = null;
            StopAndHide();
            yield break;
        }

        _animator.enabled = true;
        _animator.Rebind();
        _animator.Update(0f);
        _animator.Play(_stateName, 0, 0f);
        _animator.Update(0f);

        yield return new WaitForSecondsRealtime(_failClip.length);

        _playRoutine = null;
        StopAndHide();
    }

    private void ResetOverlay()
    {
        if (_playRoutine != null)
        {
            StopCoroutine(_playRoutine);
            _playRoutine = null;
        }

        StopAndHide();
    }

    private void StopAndHide()
    {
        if (_animator != null)
        {
            _animator.enabled = false;
            _animator.Rebind();
            _animator.Update(0f);
        }

        SetHidden();
    }

    private void SetHidden()
    {
        if (_image != null)
        {
            _image.color = new Color(1f, 0f, 0f, 0f);
        }
    }
}