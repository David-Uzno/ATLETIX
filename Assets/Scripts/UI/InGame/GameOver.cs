using System;
using UnityEngine;

public class GameOver : MonoBehaviour
{
    public static event Action RestartGame;

	[SerializeField] private float _activationDelayRestart = 0.5f;
	private float _enabledTime;
	private bool _isRestarting;

	private void OnEnable()
	{
		_isRestarting = false;
		_enabledTime = Time.unscaledTime;
		MediaPipePoseDetector.SpikeDetected += HandleSpikeDetected;
	}

	private void OnDisable()
	{
		_isRestarting = false;
		_enabledTime = 0f;
		MediaPipePoseDetector.SpikeDetected -= HandleSpikeDetected;
	}

	private void HandleSpikeDetected()
	{
		if (_isRestarting)
		{
			return;
		}

		if (Time.unscaledTime - _enabledTime < _activationDelayRestart)
		{
			return;
		}

		_isRestarting = true;
		RestartGame?.Invoke();
	}
}
