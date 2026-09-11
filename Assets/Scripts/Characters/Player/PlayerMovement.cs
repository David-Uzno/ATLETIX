using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    private const float GroundContactMinNormalY = 0.5f;

    [Header ("Jump")]
    [SerializeField] private float _jumpForce = 4f;
    private readonly HashSet<int> _groundContactIds = new();
    [SerializeField] private MediaPipePoseDetector _poseDetector;
    [SerializeField] private AudioSource _audioSource;

    [Header("References")]
    [SerializeField] private Rigidbody _rigidbody;

    private void Awake()
    {
        if (_rigidbody == null)
        {
            _rigidbody = GetComponent<Rigidbody>();
        }
    }

    private void OnEnable()
    {
        MediaPipePoseDetector.SpikeDetected += Jump;
    }

    private void OnDisable()
    {
        MediaPipePoseDetector.SpikeDetected -= Jump;
    }

    private void Jump()
    {
        if (_groundContactIds.Count == 0)
        {
            return;
        }

        Vector3 velocity = _rigidbody.linearVelocity;
        velocity.y = 0f;
        _rigidbody.linearVelocity = velocity;
        _groundContactIds.Clear();
        _rigidbody.AddForce(_jumpForce * Vector3.up, ForceMode.VelocityChange);

        if (_audioSource != null)
        {
            _audioSource.Play();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        UpdateGroundContact(collision);
    }

    private void OnCollisionStay(Collision collision)
    {
        UpdateGroundContact(collision);
    }

    private void OnCollisionExit(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Plataform"))
        {
            return;
        }

        _groundContactIds.Remove(collision.collider.GetInstanceID());
    }

    private void UpdateGroundContact(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Plataform"))
        {
            return;
        }

        int colliderId = collision.collider.GetInstanceID();
        if (HasGroundContact(collision))
        {
            _groundContactIds.Add(colliderId);
            return;
        }

        _groundContactIds.Remove(colliderId);
    }

    private static bool HasGroundContact(Collision collision)
    {
        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y >= GroundContactMinNormalY)
            {
                return true;
            }
        }

        return false;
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
        }
    }
}
