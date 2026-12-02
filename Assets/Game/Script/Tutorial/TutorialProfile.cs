using System;
using UnityEngine;

namespace MilkMaker.Tutorial
{
    [Serializable]
    public struct TutorialLine
    {
        [TextArea(2, 4)]
        public string Dialogue;

        public string Hint;
    }

    [CreateAssetMenu(
        fileName = "TutorialProfile",
        menuName = "Milk Maker/Tutorial/Profile")]
    public sealed class TutorialProfile : ScriptableObject
    {
        [Header("Settings")]
        [SerializeField, Min(0.1f)]
        private float _introductionDuration = 2.5f;

        [SerializeField, Min(0.1f)]
        private float _movementDistance = 2f;

        [SerializeField, Min(0.1f)]
        private float _farewellDuration = 3.5f;

        public float FarewellDuration => _farewellDuration;

        [Header("Dialogue")]
        [SerializeField]
        private TutorialLine _introduction = new()
        {
            Dialogue = "Well, Romeo. Welcome to work."
        };

        [SerializeField]
        private TutorialLine _movement = new()
        {
            Dialogue = "Move your legs, milkman.",
            Hint = "WASD - Move"
        };

        [SerializeField]
        private TutorialLine _pickUpBucket = new()
        {
            Dialogue = "Grab that bucket.",
            Hint = "LMB - Pick up bucket"
        };

        [SerializeField]
        private TutorialLine _placeBucket = new()
        {
            Dialogue = "Put it under the cow.",
            Hint = "LMB - Place bucket"
        };

        [SerializeField]
        private TutorialLine _milking = new()
        {
            Dialogue = "You know how to do this, don't you?",
            Hint = "LMB - Milk the cow until the bucket is full"
        };

        [SerializeField]
        private TutorialLine _collectBucket = new()
        {
            Dialogue = "Good. Now take the bucket.",
            Hint = "LMB - Collect the full bucket"
        };

        [SerializeField]
        private TutorialLine _deliverMilk = new()
        {
            Dialogue = "Bring the milk to the conveyor.",
            Hint = "LMB - Pour milk into the can"
        };

        [SerializeField]
        private TutorialLine _purchaseUpgrade = new()
        {
            Dialogue = "Work smarter, not harder.",
            Hint = "Earn enough milk and purchase an upgrade"
        };

        [SerializeField]
        private TutorialLine _farewell = new()
        {
            Dialogue = "One quintillion. Don't make Don wait."
        };

        public float IntroductionDuration =>
            _introductionDuration;

        public float MovementDistance =>
            _movementDistance;

        public TutorialLine GetLine(TutorialState state)
        {
            return state switch
            {
                TutorialState.Introduction => _introduction,
                TutorialState.Movement => _movement,
                TutorialState.PickUpBucket => _pickUpBucket,
                TutorialState.PlaceBucket => _placeBucket,
                TutorialState.Milking => _milking,
                TutorialState.CollectBucket => _collectBucket,
                TutorialState.DeliverMilk => _deliverMilk,
                TutorialState.PurchaseUpgrade => _purchaseUpgrade,
                TutorialState.Farewell => _farewell,
                _ => default
            };
        }
    }
}