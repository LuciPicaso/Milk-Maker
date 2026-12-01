using UnityEngine;
using UnityEngine.UIElements;

namespace MilkMaker.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(UIDocument))]
    public sealed class IntroSubtitlePresenter : MonoBehaviour
    {
        private VisualElement _panel;
        private Label _speaker;
        private Label _dialogue;

        private void Start()
        {
            VisualElement root =
                GetComponent<UIDocument>().rootVisualElement;

            _panel = root?.Q<VisualElement>("subtitle-panel");
            _speaker = root?.Q<Label>("speaker");
            _dialogue = root?.Q<Label>("dialogue");

            if (_panel == null ||
                _speaker == null ||
                _dialogue == null)
            {
                Debug.LogError(
                    "[IntroSubtitle] Invalid UI configuration.",
                    this);

                enabled = false;
                return;
            }

            Hide();
        }

        public void ShowBouncer(string dialogue)
        {
            Show("BOUNCER", dialogue);
        }

        public void ShowDon(string dialogue)
        {
            Show("DON BULL", dialogue);
        }

        private void Show(string speaker, string dialogue)
        {
            if (!isActiveAndEnabled || _panel == null)
                return;

            _speaker.text = speaker;
            _dialogue.text = dialogue;

            _panel.style.display = DisplayStyle.Flex;
        }

        public void Hide()
        {
            if (_panel != null)
                _panel.style.display = DisplayStyle.None;
        }
    }
}