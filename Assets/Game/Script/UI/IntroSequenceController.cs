using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace MilkMaker.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(UIDocument))]
    public sealed class IntroSequenceController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayableDirector _director;

        [Header("Scene")]
        [SerializeField] private string _gameplayScene = "SampleScene";

        [Header("Fade")]
        [SerializeField, Min(0.01f)]
        private float _fadeInDuration = 1f;

        [SerializeField, Min(0.01f)]
        private float _fadeOutDuration = 1.5f;

        private VisualElement _fadeOverlay;
        private bool _isLeaving;

        private void Start()
        {
            _fadeOverlay = GetComponent<UIDocument>()
                .rootVisualElement
                .Q<VisualElement>("fade-overlay");

            if (_director == null ||
                _director.playableAsset == null ||
                _fadeOverlay == null ||
                !Application.CanStreamedLevelBeLoaded(_gameplayScene))
            {
                Debug.LogError(
                    "[IntroSequence] Invalid configuration.",
                    this);

                if (_fadeOverlay != null)
                    _fadeOverlay.style.opacity = 0f;

                enabled = false;
                return;
            }

            UnityEngine.Cursor.visible = false;
            UnityEngine.Cursor.lockState = CursorLockMode.None;
        }

        private void Update()
        {
            if (_isLeaving)
                return;

            if (Keyboard.current != null &&
                Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                FinishIntro();
                return;
            }

            double time = _director.time;
            double duration = _director.duration;

            float fadeIn = 1f - Mathf.Clamp01(
                (float)(time / _fadeInDuration));

            float fadeOut = 1f - Mathf.Clamp01(
                (float)((duration - time) / _fadeOutDuration));

            _fadeOverlay.style.opacity =
                Mathf.Max(fadeIn, fadeOut);

            if (time >= duration - 0.001d)
                FinishIntro();
        }

        private void FinishIntro()
        {
            if (_isLeaving)
                return;

            _isLeaving = true;

            _director.Pause();
            _fadeOverlay.style.opacity = 1f;

            StartCoroutine(LoadGameplay());
        }

        private IEnumerator LoadGameplay()
        {
            yield return null;

            Time.timeScale = 1f;

            yield return SceneManager.LoadSceneAsync(
                _gameplayScene);
        }
    }
}