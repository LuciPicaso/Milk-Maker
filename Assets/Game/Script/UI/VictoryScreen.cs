using MilkMaker.Economy;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using UnityEngine.Events;
using MilkMaker.Statistics;
using System.ComponentModel.Design.Serialization;

namespace MilkMaker.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(UIDocument))]
    public sealed class VictoryScreen : MonoBehaviour
    {
        [Header("Presentation")]
        [SerializeField] private UnityEvent _onVictory = new();

        [Header("Dependencies")]
        [SerializeField] private MilkEconomy _economy;
        [SerializeField] private RunStatistics _statistics;

        [Header("Gameplay Behaviours")]
        [SerializeField] private Behaviour[] _disableOnVictory;

        [Header("Scenes")]
        [SerializeField] private string _mainMenuScene = "MainMenu";

        private Button _menuButton;

        private VisualElement _screen;
        private Label _finalBalance;
        private Label _playtime;
        private Label _totalClicks;

        private Button _restartButton;
        private Button _exitButton;

        private bool _hasWon;
        private bool _isLeaving;

#if UNITY_EDITOR
        [Header("Debug")]
        [SerializeField] private bool _debug;
#endif

        private void Start()
        {
            UIDocument document =
                GetComponent<UIDocument>();

            VisualElement root =
                document.rootVisualElement;

            _screen =
                root?.Q<VisualElement>("victory-screen");

            _finalBalance =
                root?.Q<Label>("final-balance");

            _playtime = root?.Q<Label>("playtime");
            _totalClicks = root?.Q<Label>("total-clicks");

            _restartButton =
                root?.Q<Button>("restart-button");

            _menuButton = root?.Q<Button>("menu-button");

            _exitButton =
                root?.Q<Button>("exit-button");

            if (_economy == null ||
                _screen == null ||
                _finalBalance == null ||
                _restartButton == null ||
                _menuButton == null ||
                _exitButton == null ||
                _statistics == null ||
                _playtime == null ||
                _totalClicks == null)
            {
                Debug.LogError(
                    "[VictoryScreen] Invalid configuration.",
                    this);

                enabled = false;
                return;
            }

            _screen.style.display = DisplayStyle.None;

            _restartButton.clicked += Restart;
            _menuButton.clicked += ReturnToMenu;
            _exitButton.clicked += Exit;

            _economy.OnBalanceChanged += OnBalanceChanged;

            TryComplete();
        }

        private void OnBalanceChanged(double balance)
        {
            TryComplete();
        }

        private void TryComplete()
        {
            if (!isActiveAndEnabled ||
                _hasWon ||
                _economy == null ||
                !_economy.IsGoalReached)
            {
                return;
            }

            _hasWon = true;

            _statistics.Finish();

            System.TimeSpan elapsed =
                System.TimeSpan.FromSeconds(
                    _statistics.ElapsedSeconds);

            _playtime.text =
                $"{(long)elapsed.TotalMinutes:00}:{elapsed.Seconds:00}";

            _totalClicks.text =
                _statistics.TotalClicks.ToString("N0");

            _finalBalance.text =
                $"{MilkFormatter.Format(_economy.Balance)} L";

            if (_disableOnVictory != null)
            {
                foreach (Behaviour behaviour in _disableOnVictory)
                {
                    if (behaviour != null &&
                        behaviour != this &&
                        behaviour != _economy)
                    {
                        behaviour.enabled = false;
                    }
                }
            }

            Time.timeScale = 0f;

            UnityEngine.Cursor.lockState = CursorLockMode.None;
            UnityEngine.Cursor.visible = true;

            _screen.style.display = DisplayStyle.Flex;

            _onVictory.Invoke();

#if UNITY_EDITOR
            if (_debug)
            {
                Debug.Log(
                    "[VictoryScreen] Debt cleared.",
                    this);
            }
#endif
        }

        private void Restart()
        {
            if (!_hasWon || _isLeaving)
                return;

            _isLeaving = true;

            Time.timeScale = 1f;

            SceneManager.LoadScene(
                SceneManager.GetActiveScene().buildIndex);
        }

        private void ReturnToMenu()
        {
            if (!_hasWon || _isLeaving)
                return;

            if (!Application.CanStreamedLevelBeLoaded(_mainMenuScene))
            {
                Debug.LogError(
                    $"[VictoryScreen] Scene not found: {_mainMenuScene}",
                    this);

                return;
            }

            _isLeaving = true;

            Time.timeScale = 1f;

            SceneManager.LoadScene(_mainMenuScene);
        }

        private void Exit()
        {
            if (!_hasWon || _isLeaving)
                return;

            _isLeaving = true;

            Time.timeScale = 1f;

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void OnDestroy()
        {
            if (_economy != null)
            {
                _economy.OnBalanceChanged -=
                    OnBalanceChanged;
            }

            if (_restartButton != null)
                _restartButton.clicked -= Restart;

            if (_menuButton != null)
                _menuButton.clicked -= ReturnToMenu;

            if (_exitButton != null)
                _exitButton.clicked -= Exit;

            if (_hasWon)
                Time.timeScale = 1f;
        }
    }
}