using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header ("Jump")]
    [SerializeField] private float _jumpForce = 4f;
    private bool _isJumping;
    [SerializeField] private MediaPipePoseDetector _poseDetector;
    [SerializeField] private AudioSource _audioSource;

    [Header("References")]
    [SerializeField] private Rigidbody _rigidbody;

    private void OnEnable()
    {
        ResolvePoseDetector();

        if (_poseDetector != null)
        {
            _poseDetector.SpikeDetected += Jump;
        }
    }

    private void OnDisable()
    {
        if (_poseDetector != null)
        {
            _poseDetector.SpikeDetected -= Jump;
        }
    }

    private void Jump()
    {
        if (_isJumping == false)
        {
            _rigidbody.AddForce(_jumpForce * 10 * Vector3.up);
            if (_audioSource != null)
            {
                _audioSource.Play();
            }

            _isJumping = true;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Plataform"))
        {
            _isJumping = false;
        }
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
