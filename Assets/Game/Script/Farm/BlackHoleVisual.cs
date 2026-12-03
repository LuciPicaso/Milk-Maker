using MilkMaker.Upgrades;
using UnityEngine;

namespace MilkMaker.Farm
{
    [DisallowMultipleComponent]
    public sealed class BlackHoleVisual : MonoBehaviour
    {
        [Header("Dependencies")]
        [SerializeField] private UpgradeService _upgrades;
        [SerializeField] private UpgradeProfile _profile;

        [Header("Visuals")]
        [SerializeField] private Transform _core;
        [SerializeField] private Transform _ring;
        [SerializeField] private ParticleSystem _droplets;
        [SerializeField] private LineRenderer[] _streams;

        [Header("Stream Settings")]
        [SerializeField, Min(2)] private int _segments = 16;
        [SerializeField] private float _height = 3f;
        [SerializeField] private float _radius = 2f;
        [SerializeField] private float _waveAmplitude = 0.2f;
        [SerializeField] private float _waveFrequency = 12f;
        [SerializeField] private float _waveSpeed = 4f;

        [Header("Progression")]
        [SerializeField] private float _baseEmission = 60f;
        [SerializeField] private float _emissionPerLevel = 30f;
        [SerializeField] private float _scalePerLevel = 0.1f;

        [Header("Rotation")]
        [SerializeField] private float _ringSpeed = 45f;

        private Vector3 _baseCoreScale;

        private void Awake()
        {
            if (_core != null)
                _baseCoreScale = _core.localScale;

            if (_streams == null)
                return;

            foreach (LineRenderer stream in _streams)
            {
                if (stream == null)
                    continue;

                stream.useWorldSpace = false;
                stream.positionCount = _segments;
            }
        }

        private void OnEnable()
        {
            if (_upgrades != null)
            {
                _upgrades.OnUpgradePurchased +=
                    OnUpgradePurchased;

                ApplyLevel(_upgrades.GetLevel(_profile));
            }
        }

        private void OnDisable()
        {
            if (_upgrades != null)
            {
                _upgrades.OnUpgradePurchased -=
                    OnUpgradePurchased;
            }
        }

        private void OnUpgradePurchased(
            UpgradeProfile profile,
            int level)
        {
            if (profile == _profile)
                ApplyLevel(level);
        }

        private void ApplyLevel(int level)
        {
            int steps = Mathf.Max(0, level - 1);

            if (_core != null)
            {
                _core.localScale = _baseCoreScale *
                    (1f + steps * _scalePerLevel);
            }

            if (_droplets != null)
            {
                var emission = _droplets.emission;

                emission.rateOverTime =
                    _baseEmission +
                    steps * _emissionPerLevel;
            }
        }

        private void Update()
        {
            if (_ring != null)
            {
                _ring.Rotate(
                    Vector3.up,
                    _ringSpeed * Time.deltaTime,
                    Space.Self);
            }

            UpdateStreams();
        }

        private void UpdateStreams()
        {
            if (_streams == null)
                return;

            float time = Time.time * _waveSpeed;

            for (int i = 0; i < _streams.Length; i++)
            {
                LineRenderer stream = _streams[i];

                if (stream == null)
                    continue;

                float angle = i * Mathf.PI * 2f /
                    _streams.Length;

                Vector3 radial = new(
                    Mathf.Cos(angle),
                    0f,
                    Mathf.Sin(angle));

                Vector3 tangent = new(
                    -radial.z,
                    0f,
                    radial.x);

                for (int j = 0; j < _segments; j++)
                {
                    float t = j / (float)(_segments - 1);

                    float radius = Mathf.Lerp(
                        _radius, 0f, t);

                    float y = Mathf.Lerp(
                        -_height, 0f, t);

                    float wave = Mathf.Sin(
                        t * _waveFrequency +
                        time + i * 2f);

                    float envelope = Mathf.Sin(
                        t * Mathf.PI);

                    Vector3 position =
                        radial * radius +
                        Vector3.up * y +
                        tangent * wave *
                        _waveAmplitude * envelope;

                    stream.SetPosition(j, position);
                }
            }
        }
    }
}