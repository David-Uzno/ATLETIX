using UnityEngine;

public class GameOver : MonoBehaviour
{
	[SerializeField] private float _activationDelayRestart = 0.5f;

    [Header("References")]
    [SerializeField] private GameManager _gameManager;
	[SerializeField] private MediaPipePoseDetector _poseDetector;
	private float _enabledTime;
	private bool _isRestarting;

	private void OnEnable()
	{
		_isRestarting = false;
		_enabledTime = Time.unscaledTime;
		ResolvePoseDetector();

		if (_poseDetector != null)
		{
			_poseDetector.SpikeDetected += RestartGame;
		}
	}

	private void OnDisable()
	{
		_isRestarting = false;
		_enabledTime = 0f;

		if (_poseDetector != null)
		{
			_poseDetector.SpikeDetected -= RestartGame;
		}
	}

	private void RestartGame()
	{
		if (_isRestarting)
		{
			return;
		}

		if (Time.unscaledTime - _enabledTime < _activationDelayRestart)
		{
			return;
		}

        ResolveGameManager();

		if (_gameManager == null)
		{
			return;
		}

		_isRestarting = true;
		_gameManager.RestartGame();
	}

	private void ResolvePoseDetector()
	{
		if (_poseDetector != null)
		{
			return;
		}

		_poseDetector = GetComponentInParent<MediaPipePoseDetector>();
		if (_poseDetector == null)
		{
			_poseDetector = FindFirstObjectByType<MediaPipePoseDetector>();
			if (_poseDetector == null)
			{
				Debug.LogWarning("GameOver: Componente de MediaPipePoseDetector no encontrado en la escena.");
				return;
			}
		}
	}

    private void ResolveGameManager()
    {
        if (_gameManager != null)
		{
			return;
		}

		_gameManager = GetComponentInParent<GameManager>();
		if (_gameManager == null)
		{
			_gameManager = FindFirstObjectByType<GameManager>();
			if (_gameManager == null)
			{
				Debug.LogWarning("GameOver: Componente de GameManager no encontrado en la escena.");
				return;
			}
		}
    }
}
