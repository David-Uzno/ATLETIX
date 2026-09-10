using System;
using UnityEngine;

public class PlayerLife : MonoBehaviour
{
    public static event Action<sbyte, bool> LifeLost;

    [Header("Life")]
    [SerializeField] private sbyte _life = 3;
    [SerializeField] private sbyte _maxLife = 3;

    [Header("Damage")]
    [SerializeField] private float _damageCooldown = 0.5f;
    private float _lastDamageTime;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        LifeLost = null;
    }

    private void Start()
    {
        ResetLife();
    }

    public void ResetLife()
    {
        _life = _maxLife;
        _lastDamageTime = 0f;
    }

    private void OnTriggerEnter(Collider collider)
    {
        if (!collider.CompareTag("Enemy"))
        {
            return;
        }

        if (Time.time < _lastDamageTime + _damageCooldown)
        {
            return;
        }

        TakeDamage();
    }

    private void TakeDamage()
    {
        if (_life <= 0)
        {
            return;
        }

        _lastDamageTime = Time.time;
        _life--;

        bool isFatal = _life <= 0;
        LifeLost?.Invoke(_life, isFatal);

        if (isFatal)
        {
            GameManager.Instance?.TriggerGameOver();
        }
    }
}
