using System;
using Stopwatch = System.Diagnostics.Stopwatch;
using Mediapipe.Tasks.Components.Containers;
using Mediapipe.Unity.Sample.PoseLandmarkDetection;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class MediaPipePoseDetector : MonoBehaviour
{
    private const int NoseIndex = 0;
    private const int LeftEarIndex = 7;
    private const int RightEarIndex = 8;
    private const int LeftShoulderIndex = 11;
    private const int RightShoulderIndex = 12;
    private const int LeftHipIndex = 23;
    private const int RightHipIndex = 24;
    private const float MaximumPoseAgeSeconds = 0.25f;

    [SerializeField, Min(0f)] private float _detectionThreshold = 0.08f;
    [SerializeField, Range(0.01f, 1f)] private float _smoothingFactor = 0.2f;
    [SerializeField, Range(0f, 1f)] private float _minimumConfidence = 0.25f;

    [Header("References")]
    [SerializeField] private PoseLandmarkerRunner _poseLandmarkerRunner;

    private bool _hasFilteredValue;
    private float _filteredY;
    private bool _isInSpikeState;

    public readonly struct PosePoint
    {
        public PosePoint(Vector2 position, float confidence)
        {
            Position = position;
            Confidence = confidence;
        }

        public Vector2 Position { get; }
        public float Confidence { get; }

        public bool IsVisible(float threshold)
        {
            return Confidence >= threshold;
        }
    }

    public static event Action SpikeDetected;

    public long LastPoseUpdateTimestamp => _poseLandmarkerRunner != null ? _poseLandmarkerRunner.LastPoseUpdateTimestamp : 0L;

    private void OnEnable()
    {
        global::GameOver.RestartGame += ResetFilter;
    }

    private void OnDisable()
    {
        global::GameOver.RestartGame -= ResetFilter;
    }

    private void Awake()
    {
        ResolveRunner();
        ResetFilter();
    }

    private void LateUpdate()
    {
        if (_poseLandmarkerRunner == null)
        {
            ResolveRunner();
        }

        if (_poseLandmarkerRunner == null)
        {
            ResetFilter();
            return;
        }

        long elapsedTicks = Stopwatch.GetTimestamp() - _poseLandmarkerRunner.LastPoseUpdateTimestamp;
        double elapsedSeconds = elapsedTicks / (double)Stopwatch.Frequency;
        if (elapsedSeconds > MaximumPoseAgeSeconds)
        {
            ResetFilter();
            return;
        }

        if (!TryGetHeadPoint(out PosePoint head) || !head.IsVisible(_minimumConfidence))
        {
            ResetFilter();
            return;
        }

        float currentY = head.Position.y;
        if (!_hasFilteredValue)
        {
            _filteredY = currentY;
            _hasFilteredValue = true;
            return;
        }

        _filteredY = Mathf.Lerp(_filteredY, currentY, _smoothingFactor);
        float deviation = Mathf.Abs(currentY - _filteredY);

        if (!_isInSpikeState && deviation >= _detectionThreshold)
        {
            SpikeDetected?.Invoke();
            _isInSpikeState = true;
        }
        else if (_isInSpikeState && deviation <= _detectionThreshold * 0.5f)
        {
            _isInSpikeState = false;
        }
    }

    public bool TryGetHeadPoint(out PosePoint point)
    {
        if (TryGetLandmark(NoseIndex, out point))
        {
            return true;
        }

        return TryGetMidpoint(LeftEarIndex, RightEarIndex, out point);
    }

    public bool TryGetChestPoint(out PosePoint point)
    {
        if (TryGetMidpoint(LeftShoulderIndex, RightShoulderIndex, out PosePoint shoulderMidpoint) &&
            TryGetMidpoint(LeftHipIndex, RightHipIndex, out PosePoint hipMidpoint))
        {
            point = new PosePoint((shoulderMidpoint.Position + hipMidpoint.Position) * 0.5f, Mathf.Min(shoulderMidpoint.Confidence, hipMidpoint.Confidence));
            return true;
        }

        point = default;
        return false;
    }

    private bool TryGetMidpoint(int leftIndex, int rightIndex, out PosePoint point)
    {
        if (TryGetLandmark(leftIndex, out PosePoint left) && TryGetLandmark(rightIndex, out PosePoint right))
        {
            point = new PosePoint((left.Position + right.Position) * 0.5f, Mathf.Min(left.Confidence, right.Confidence));
            return true;
        }

        point = default;
        return false;
    }

    private bool TryGetLandmark(int index, out PosePoint point)
    {
        if (_poseLandmarkerRunner == null || !_poseLandmarkerRunner.TryGetPrimaryPoseLandmarks(out NormalizedLandmarks poseLandmarks))
        {
            point = default;
            return false;
        }

        if (poseLandmarks.landmarks == null || (uint)index >= poseLandmarks.landmarks.Count)
        {
            point = default;
            return false;
        }

        NormalizedLandmark landmark = poseLandmarks.landmarks[index];
        float confidence = GetConfidence(landmark);
        point = new PosePoint(new Vector2(landmark.x, landmark.y), confidence);
        return confidence > 0f;
    }

    private void ResolveRunner()
    {
        if (_poseLandmarkerRunner != null)
        {
            return;
        }

        _poseLandmarkerRunner = GetComponentInParent<PoseLandmarkerRunner>();
        if (_poseLandmarkerRunner == null)
        {
            _poseLandmarkerRunner = FindFirstObjectByType<PoseLandmarkerRunner>();
        }
    }

    private void ResetFilter()
    {
        _hasFilteredValue = false;
        _filteredY = 0f;
        _isInSpikeState = false;
    }

    private static float GetConfidence(NormalizedLandmark landmark)
    {
        float visibility = landmark.visibility ?? 1f;
        float presence = landmark.presence ?? 1f;
        return Mathf.Min(visibility, presence);
    }
}