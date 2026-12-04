using MilkMaker.Economy;
using MilkMaker.Settings;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace MilkMaker.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(UIDocument))]
    public sealed class PauseMenuScreen : MonoBehaviour
    {
        [SerializeField] private MilkEconomy _economy;

        private VisualElement _screen;
        private SettingsPresenter _presenter;

        private bool _isPaused;
        private int _resumeFrame = -1;

        private void Start()
        {
            VisualElement root =
                GetComponent<UIDocument>().rootVisualElement;

            _screen = root?.Q<VisualElement>("pause-screen");

            VisualElement settingsPage =
                root?.Q<VisualElement>("settings-page");

            if (_economy == null ||
                _screen == null ||
                settingsPage == null)
            {
                Debug.LogError(
                    "[PauseMenu] Invalid configuration.",
                    this);

                enabled = false;
                return;
            }

            _presenter = new SettingsPresenter(
                settingsPage,
                RequestResume);

            settingsPage
                .Q<Button>("settings-back-button")
                .text = "RESUME";

            _screen.style.display = DisplayStyle.None;
        }

        private void Update()
        {
            if (_economy.IsGoalReached)
            {
                _resumeFrame = -1;
                _isPaused = false;

                _screen.style.display = DisplayStyle.None;

                enabled = false;
                return;
            }

            if (_resumeFrame >= 0)
            {
                if (Time.frameCount > _resumeFrame)
                    Resume();

                return;
            }

            Keyboard keyboard = Keyboard.current;

            if (keyboard == null ||
                !keyboard.escapeKey.wasPressedThisFrame)
            {
                return;
            }

            if (_isPaused)
                RequestResume();
            else
                Pause();
        }

        private void Pause()
        {
            _isPaused = true;

            Time.timeScale = 0f;

            UnityEngine.Cursor.lockState =
                CursorLockMode.None;

            UnityEngine.Cursor.visible = true;

            _presenter.Refresh();

            _screen.style.display = DisplayStyle.Flex;
        }

        private void RequestResume()
        {
            if (!_isPaused || _economy.IsGoalReached)
                return;

            _resumeFrame = Time.frameCount;
        }

        private void Resume()
        {
            GameSettings.Save();

            _resumeFrame = -1;
            _isPaused = false;

            _screen.style.display = DisplayStyle.None;

            Time.timeScale = 1f;

            UnityEngine.Cursor.lockState =
                CursorLockMode.Locked;

            UnityEngine.Cursor.visible = false;
        }

        private void OnDestroy()
        {
            _presenter?.Dispose();

            if (_isPaused)
            {
                GameSettings.Save();
                Time.timeScale = 1f;
            }
        }
    }
}