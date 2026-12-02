using MilkMaker.Tutorial;
using UnityEngine;
using UnityEngine.UIElements;

namespace MilkMaker.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(UIDocument))]
    public sealed class TutorialPresenter : MonoBehaviour
    {
        [SerializeField]
        private TutorialController _tutorial;

        private VisualElement _panel;
        private Label _dialogue;
        private Label _hint;

        private void OnEnable()
        {
            VisualElement root =
                GetComponent<UIDocument>().rootVisualElement;

            _panel = root?.Q<VisualElement>("tutorial-panel");
            _dialogue = root?.Q<Label>("dialogue");
            _hint = root?.Q<Label>("hint");

            if (_tutorial == null ||
                _tutorial.Profile == null ||
                _panel == null ||
                _dialogue == null ||
                _hint == null)
            {
                Debug.LogError(
                    "[TutorialPresenter] Invalid configuration.",
                    this);

                enabled = false;
                return;
            }

            _tutorial.OnStateChanged += Render;

            Render(_tutorial.CurrentState);
        }

        private void OnDisable()
        {
            if (_tutorial != null)
                _tutorial.OnStateChanged -= Render;

            if (_panel != null)
                _panel.style.display = DisplayStyle.None;
        }

        private void Render(TutorialState state)
        {
            if (state == TutorialState.Inactive ||
                state == TutorialState.Completed)
            {
                _panel.style.display = DisplayStyle.None;
                return;
            }

            TutorialLine line = _tutorial.Profile.GetLine(state);

            _dialogue.text = line.Dialogue;
            _hint.text = string.IsNullOrEmpty(line.Hint)
                ? "F1 - Skip tutorial"
                : $"{line.Hint}\nF1 - Skip tutorial";

            _hint.style.display = DisplayStyle.Flex;

            _panel.style.display = DisplayStyle.Flex;
        }
    }
}