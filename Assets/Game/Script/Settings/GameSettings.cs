using UnityEngine;

namespace MilkMaker.Settings
{
    public static class GameSettings
    {
        private const string SensitivityKey =
            "MilkMaker.MouseSensitivity";

        private const string VolumeKey =
            "MilkMaker.MasterVolume";

        public const float DefaultSensitivity = 0.12f;
        public const float DefaultVolume = 0.7f;

        public const float MinSensitivity = 0.02f;
        public const float MaxSensitivity = 0.3f;

        public static float MouseSensitivity
        {
            get;
            private set;
        } = DefaultSensitivity;

        public static float MasterVolume
        {
            get;
            private set;
        } = DefaultVolume;

        [RuntimeInitializeOnLoadMethod(
            RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Load()
        {
            MouseSensitivity = Mathf.Clamp(
                PlayerPrefs.GetFloat(
                    SensitivityKey,
                    DefaultSensitivity),
                MinSensitivity,
                MaxSensitivity);

            MasterVolume = Mathf.Clamp01(
                PlayerPrefs.GetFloat(
                    VolumeKey,
                    DefaultVolume));

            AudioListener.volume = MasterVolume;
        }

        public static void SetSensitivity(float value)
        {
            MouseSensitivity = Mathf.Clamp(
                value,
                MinSensitivity,
                MaxSensitivity);

            PlayerPrefs.SetFloat(
                SensitivityKey,
                MouseSensitivity);
        }

        public static void SetVolume(float value)
        {
            MasterVolume = Mathf.Clamp01(value);

            AudioListener.volume = MasterVolume;

            PlayerPrefs.SetFloat(
                VolumeKey,
                MasterVolume);
        }

        public static void ResetDefaults()
        {
            SetSensitivity(DefaultSensitivity);
            SetVolume(DefaultVolume);

            Save();
        }

        public static void Save()
        {
            PlayerPrefs.Save();
        }
    }
}