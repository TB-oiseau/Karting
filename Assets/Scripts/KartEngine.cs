
using UnityEngine;

namespace SimulationCourse
{
    public sealed class KartEngine : MonoBehaviour
    {
        [Header("RPM settings")]
        [SerializeField] private float _idleRpm = 1000f;
        [SerializeField] private float _maxRpm = 8000f;
        [SerializeField] private float _revLimiterRpm = 7500f;

        [Header("Torque curve")]
        [SerializeField] private AnimationCurve _torqueCurve =
            new AnimationCurve(
                new Keyframe(1000f, 25f),
                new Keyframe(3000f, 38f),
                new Keyframe(5000f, 40f),
                new Keyframe(6500f, 35f),
                new Keyframe(8000f, 15f));

        [Header("Inertia & response")]
        [SerializeField] private float _flywheelInertia = 0.2f;
        [SerializeField] private float _throttleResponse = 5f;

        [Header("Losses & load")]
        [SerializeField] private float _engineFrictionCoeff = 0.003f;
        [SerializeField] private float _loadTorqueCoeff = 1f;

        private float _invInertiaFactor;

        public float CurrentRpm { get; private set; }
        public float CurrentTorque { get; private set; }
        public float SmoothedThrottle { get; private set; }
        public float RevLimiterFactor { get; private set; } = 1f;

        public float MaxRpm => _maxRpm;

        private void Awake()
        {
            CurrentRpm = _idleRpm;
            _invInertiaFactor = 60f / (2f * Mathf.PI *
                Mathf.Max(_flywheelInertia, 0.0001f));
        }

        public float Simulate(
            float throttleInput,
            float forwardSpeed,
            float gearRatio,
            float wheelRadius,
            float deltaTime)
        {
            float targetThrottle = Mathf.Clamp01(throttleInput);

            SmoothedThrottle = Mathf.MoveTowards(
                SmoothedThrottle,
                targetThrottle,
                _throttleResponse * deltaTime);

            UpdateRevLimiterFactor();

            float driveTorque =
                _torqueCurve.Evaluate(CurrentRpm) *
                SmoothedThrottle *
                RevLimiterFactor;

            float frictionTorque =
                _engineFrictionCoeff * CurrentRpm;

            float loadTorque =
                _loadTorqueCoeff * Mathf.Abs(forwardSpeed);

            float netTorque = driveTorque - frictionTorque - loadTorque;

            CurrentRpm += netTorque * _invInertiaFactor * deltaTime;

            float wheelRpm =
                Mathf.Abs(forwardSpeed) /
                Mathf.Max(wheelRadius, 0.0001f) *
                60f / (2f * Mathf.PI);

            CurrentRpm = Mathf.Clamp(
                Mathf.Max(CurrentRpm, wheelRpm * gearRatio),
                _idleRpm,
                _maxRpm);

            CurrentTorque = driveTorque;

            return CurrentTorque;
        }

        private void UpdateRevLimiterFactor()
        {
            if (CurrentRpm <= _revLimiterRpm)
            {
                RevLimiterFactor = 1f;
                return;
            }

            if (CurrentRpm >= _maxRpm)
            {
                RevLimiterFactor = 0f;
                return;
            }

            float t = (CurrentRpm - _revLimiterRpm) /
                      (_maxRpm - _revLimiterRpm);

            RevLimiterFactor = 1f - t;
        }
    }
}
