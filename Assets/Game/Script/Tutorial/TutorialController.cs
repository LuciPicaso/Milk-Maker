using System;
using MilkMaker.Items;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MilkMaker.Tutorial
{
    public enum TutorialState
    {
        Inactive,
        Introduction,
        Movement,
        PickUpBucket,
        PlaceBucket,
        Milking,
        CollectBucket,
        DeliverMilk,
        PurchaseUpgrade,
        Farewell,
        Completed
    }

    [DisallowMultipleComponent]
    public sealed class TutorialController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TutorialProfile _profile;
        [SerializeField] private Transform _player;
        [SerializeField] private ItemHolder _itemHolder;
        [SerializeField] private Bucket _bucket;

#if UNITY_EDITOR
        [Header("Debug")]
        [SerializeField] private bool _debug;
#endif

        private Vector3 _startPosition;
        private float _stateTime;

        private bool _movementSatisfied;
        private bool _pickupSatisfied;
        private bool _placedSatisfied;
        private bool _milkingSatisfied;
        private bool _collectSatisfied;
        private bool _deliverySatisfied;
        private bool _purchaseSatisfied;

        public TutorialState CurrentState { get; private set; }

        public TutorialProfile Profile => _profile;

        public event Action<TutorialState> OnStateChanged;

        private void Start()
        {
            if (_profile == null ||
                _player == null ||
                _itemHolder == null||
                _bucket == null)
            {
                Debug.LogError(
                    "[Tutorial] Invalid configuration.",
                    this);

                enabled = false;
                return;
            }

            _startPosition = _player.position;
            _pickupSatisfied = _itemHolder.HeldBucket == _bucket;

            _bucket.OnMilkChanged += HandleMilkChanged;

            SetState(TutorialState.Introduction);
        }

        private void LateUpdate()
        {
            if (Time.timeScale <= 0f)
                return;

            if (CurrentState == TutorialState.Introduction ||
                CurrentState == TutorialState.Movement)
            {
                CheckMovement();
            }

            Keyboard keyboard = Keyboard.current;

            if (keyboard != null &&
                keyboard.f1Key.wasPressedThisFrame)
            {
                SkipTutorial();
                return;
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
                        SetState(TutorialState.PlaceBucket);

                    break;

                case TutorialState.PlaceBucket:

                    if (_placedSatisfied)
                        SetState(TutorialState.Milking);

                    break;

                case TutorialState.Milking:

                    if (_milkingSatisfied)
                        SetState(TutorialState.CollectBucket);

                    break;

                case TutorialState.CollectBucket:

                    if (_collectSatisfied)
                        SetState(TutorialState.DeliverMilk);

                    break;

                case TutorialState.DeliverMilk:

                    if (_deliverySatisfied)
                        SetState(TutorialState.PurchaseUpgrade);

                    break;

                case TutorialState.PurchaseUpgrade:

                    if (_purchaseSatisfied)
                        SetState(TutorialState.Farewell);

                    break;

                case TutorialState.Farewell:

                    _stateTime += Time.deltaTime;

                    if (_stateTime >= _profile.FarewellDuration)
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
                _bucket == null ||
                _itemHolder == null ||
                _itemHolder.HeldBucket != _bucket)
            {
                return;
            }

            _pickupSatisfied = true;

            if (_milkingSatisfied && _bucket.IsFull)
                _collectSatisfied = true;
        }

        public void NotifyBucketPlaced()
        {
            if (!isActiveAndEnabled ||
                _bucket == null ||
                _bucket.CurrentSocket == null ||
                !_bucket.CurrentSocket.AllowsManualMilking)
            {
                return;
            }

            _placedSatisfied = true;

            if (_bucket.IsFull)
                _milkingSatisfied = true;
        }

        public void NotifyMilkPoured()
        {
            if (!isActiveAndEnabled ||
                !_collectSatisfied ||
                _itemHolder.HeldBucket != _bucket ||
                !_bucket.IsEmpty)
            {
                return;
            }

            _deliverySatisfied = true;
        }

        public void NotifyUpgradePurchased()
        {
            if (!isActiveAndEnabled)
                return;

            _purchaseSatisfied = true;
        }

        public void SkipTutorial()
        {
            if (!isActiveAndEnabled ||
                CurrentState == TutorialState.Inactive ||
                CurrentState == TutorialState.Completed)
            {
                return;
            }

            Complete();
        }

        private void HandleMilkChanged(double amount)
        {
            if (_bucket.CurrentSocket != null &&
                _bucket.CurrentSocket.AllowsManualMilking &&
                _bucket.IsFull)
            {
                _milkingSatisfied = true;
            }
        }

        private void OnDisable()
        {
            if (_bucket != null)
                _bucket.OnMilkChanged -= HandleMilkChanged;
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