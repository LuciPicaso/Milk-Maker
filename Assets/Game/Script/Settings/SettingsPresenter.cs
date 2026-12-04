using System;
using MilkMaker.Settings;
using UnityEngine.UIElements;

namespace MilkMaker.UI
{
    public sealed class SettingsPresenter : IDisposable
    {
        private readonly Slider _sensitivity;
        private readonly Slider _volume;

        private readonly Label _sensitivityValue;
        private readonly Label _volumeValue;

        private readonly Button _reset;
        private readonly Button _back;

        private readonly Action _onBack;

        public SettingsPresenter(
            VisualElement root,
            Action onBack)
        {
            _onBack = onBack;

            _sensitivity =
                root.Q<Slider>("sensitivity-slider");

            _volume =
                root.Q<Slider>("volume-slider");

            _sensitivityValue =
                root.Q<Label>("sensitivity-value");

            _volumeValue =
                root.Q<Label>("volume-value");

            _reset = root.Q<Button>("reset-button");
            _back = root.Q<Button>("settings-back-button");

            _sensitivity.RegisterValueChangedCallback(
                OnSensitivityChanged);

            _volume.RegisterValueChangedCallback(
                OnVolumeChanged);

            _reset.clicked += Reset;
            _back.clicked += Back;

            Refresh();
        }

        public void Refresh()
        {
            _sensitivity.SetValueWithoutNotify(
                GameSettings.MouseSensitivity);

            _volume.SetValueWithoutNotify(
                GameSettings.MasterVolume);

            RefreshLabels();
        }

        private void OnSensitivityChanged(
            ChangeEvent<float> evt)
        {
            GameSettings.SetSensitivity(evt.newValue);

            RefreshLabels();
        }

        private void OnVolumeChanged(
            ChangeEvent<float> evt)
        {
            GameSettings.SetVolume(evt.newValue);

            RefreshLabels();
        }

        private void RefreshLabels()
        {
            _sensitivityValue.text =
                $"{GameSettings.MouseSensitivity:F2}";

            _volumeValue.text =
                $"{GameSettings.MasterVolume:P0}";
        }

        private void Reset()
        {
            GameSettings.ResetDefaults();

            Refresh();
        }

        private void Back()
        {
            GameSettings.Save();

            _onBack?.Invoke();
        }

        public void Dispose()
        {
            _sensitivity.UnregisterValueChangedCallback(
                OnSensitivityChanged);

            _volume.UnregisterValueChangedCallback(
                OnVolumeChanged);

            _reset.clicked -= Reset;
            _back.clicked -= Back;
        }
    }
}