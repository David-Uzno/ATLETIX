using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Instance = null;
    }

    [Header("Points")]
    [SerializeField] private Score _score;
    [SerializeField] private Record _record;

    [Header("Panels")]
    [SerializeField] private GameObject _pausePanel;
    private bool _isPause;
    [SerializeField] private GameOver _gameOver;
    private bool _isGameOver;

    [Header("Inputs")]
    [SerializeField] private PlayerInput _playerInput;

    private ObjectPool _objectPool;
    private EnemySpawner _enemySpawner;
    private InputAction _pauseAction;
    private bool _pauseWarningLogged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        global::GameOver.RestartGame += RestartGame;
    }

    private void Start()
    {
        Time.timeScale = 1f;
        ResolveReferences();
    }

    private void OnDestroy()
    {
        global::GameOver.RestartGame -= RestartGame;

        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Update()
    {
        Pause();
    }

    private void Pause()
    {
        if (_isGameOver) return;

        InputAction pauseAction = ResolvePauseAction();
        if (pauseAction == null || _pausePanel == null)
        {
            return;
        }

        if (pauseAction.WasPressedThisFrame())
        {
            _isPause = !_isPause;

            if (_isPause)
            {
                _pausePanel.gameObject.SetActive(true);
                Time.timeScale = 0f;
            }
            else
            {
                _pausePanel.gameObject.SetActive(false);
                Time.timeScale = 1f;
            }
        }
    }

    public async void TriggerGameOver()
    {
        if (_isGameOver)
        {
            return;
        }

        _isGameOver = true;
        Time.timeScale = 0f;

        _gameOver.gameObject.SetActive(true);
        await _record.SyncFromScoreAsync();
    }

    public void RestartGame()
    {   
        if (_objectPool == null)
        {
            _objectPool = FindFirstObjectByType<ObjectPool>();
        }

        if (_enemySpawner == null)
        {
            _enemySpawner = FindFirstObjectByType<EnemySpawner>();
        }

        FindFirstObjectByType<PlayerLife>()?.ResetLife();
        _objectPool?.ResetForRestart();
        _enemySpawner?.ResetForRestart();

        _score?.ResetScore();
        _gameOver.gameObject.SetActive(false);
        _isGameOver = false;
        Time.timeScale = 1f;
    }

    private void ResolveReferences()
    {
        if (_record == null)
        {        
            _record = FindFirstObjectByType<Record>();
            if (_record == null)
            {
                Debug.LogWarning("GameManager: Componente de Record no encontrado en la escena.");
            }
        }

        if (_gameOver == null)
        {
            _gameOver = FindFirstObjectByType<GameOver>(FindObjectsInactive.Include);
            if (_gameOver == null)
            {
                Debug.LogWarning("GameManager: Componente de GameOver no encontrado en la escena.");
            }
        }

        if (_playerInput == null)
        {
            _playerInput = FindFirstObjectByType<PlayerInput>();
            if (_playerInput == null)
            {
                Debug.LogWarning("GameManager: Componente de PlayerInput no encontrado en la escena.");
            }
        }

        if (_enemySpawner == null)
        {
            _enemySpawner = FindFirstObjectByType<EnemySpawner>();
            if (_enemySpawner == null)
            {
                Debug.LogWarning("GameManager: Componente de EnemySpawner no encontrado en la escena.");
            }
        }
    }

    private InputAction ResolvePauseAction()
    {
        if (_pauseAction != null)
        {
            return _pauseAction;
        }

        if (_playerInput == null)
        {
            return null;
        }

        _pauseAction = _playerInput.actions?.FindAction("Pause", false);
        if (_pauseAction == null && !_pauseWarningLogged)
        {
            Debug.LogWarning("GameManager: La acción Pause no existe en el InputActionAsset actual; la pausa queda deshabilitada en esta escena.");
            _pauseWarningLogged = true;
        }

        return _pauseAction;
    }
}
