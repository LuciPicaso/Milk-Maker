using UnityEngine;

namespace MilkMaker.Statistics
{
    [DisallowMultipleComponent]
    public sealed class RunStatistics : MonoBehaviour
    {
        private double _startTime;
        private double _finalTime;
        private bool _isFinished;

        public long TotalClicks { get; private set; }

        public double ElapsedSeconds =>
            _isFinished
                ? _finalTime
                : System.Math.Max(
                    0d,
                    Time.timeAsDouble - _startTime);

        private void Awake()
        {
            _startTime = Time.timeAsDouble;
        }

        public void RegisterClick()
        {
            if (_isFinished || Time.timeScale <= 0f)
                return;

            TotalClicks++;
        }

        public void Finish()
        {
            if (_isFinished)
                return;

            _finalTime = ElapsedSeconds;
            _isFinished = true;
        }
    }
}