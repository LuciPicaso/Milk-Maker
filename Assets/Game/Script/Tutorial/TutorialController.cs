using System;
using MilkMaker.Items;
using UnityEngine;

namespace MilkMaker.Tutorial
{
    public enum TutorialState
    {
        Inactive,
        Introduction,
        Movement,
        PickUpBucket,
        Completed
    }

    [DisallowMultipleComponent]
    public sealed class TutorialController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TutorialProfile _profile;
        [SerializeField] private Transform _player;
        [SerializeField] private ItemHolder _itemHolder;

#if UNITY_EDITOR
        [Header("Debug")]
        [SerializeField] private bool _debug;
#endif

        private Vector3 _startPosition;
        private float _stateTime;

        private bool _movementSatisfied;
        private bool _pickupSatisfied;

        public TutorialState CurrentState { get; private set; }

        public TutorialProfile Profile => _profile;

        public event Action<TutorialState> OnStateChanged;

        private void Start()
        {
            if (_profile == null ||
                _player == null ||
                _itemHolder == null)
            {
                Debug.LogError(
                    "[Tutorial] Invalid configuration.",
                    this);

                enabled = false;
                return;
            }

            _startPosition = _player.position;
            _pickupSatisfied = _itemHolder.HasItem;

            SetState(TutorialState.Introduction);
        }

        private void LateUpdate()
        {
            if (CurrentState == TutorialState.Introduction ||
                CurrentState == TutorialState.Movement)
            {
                CheckMovement();
            }

            switch (CurrentState)
            {
                case TutorialState.Introduction:

                    _stateTime += Time.deltaTime;

                    if (_stateTime >= _profile.IntroductionDuration)
                        SetState(TutorialState.Movement);

                    break;

                case TutorialState.Movement:

                    if (_movementSatisfied)
                        SetState(TutorialState.PickUpBucket);

                    break;

                case TutorialState.PickUpBucket:

                    if (_pickupSatisfied)
                        Complete();

                    break;
            }
        }

        private void CheckMovement()
        {
            if (_movementSatisfied)
                return;

            Vector3 offset = _player.position - _startPosition;

            offset.y = 0f;

            float distance = _profile.MovementDistance;

            _movementSatisfied =
                offset.sqrMagnitude >= distance * distance;
        }

        public void NotifyBucketPickedUp()
        {
            if (!isActiveAndEnabled ||
                _itemHolder == null ||
                !_itemHolder.HasItem)
            {
                return;
            }

            _pickupSatisfied = true;
        }

        private void SetState(TutorialState state)
        {
            if (CurrentState == state)
                return;

            CurrentState = state;
            _stateTime = 0f;

#if UNITY_EDITOR
            if (_debug)
                Debug.Log($"[Tutorial] State: {state}", this);
#endif

            OnStateChanged?.Invoke(state);
        }

        private void Complete()
        {
            SetState(TutorialState.Completed);

            enabled = false;
        }
    }
}