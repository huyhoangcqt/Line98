using System;
using Line98.Presentation;
using UnityEngine;

namespace Line98.Services
{
    /// <summary>The player's audio choices, stored with PlayerPrefs.</summary>
    public sealed class AudioPreferences
    {
        public IVolumeSetting Music { get; } = new VolumePreference("Line98.Music", 0.6f);
        public IVolumeSetting Sound { get; } = new VolumePreference("Line98.Sound", 1f);
        public ITrackSetting Track { get; } = new TrackPreference("Line98.Track");

        /// <summary>Writes to disk. Changes are remembered in memory until then.</summary>
        public void Save()
        {
            PlayerPrefs.Save();
        }

        private sealed class VolumePreference : IVolumeSetting
        {
            private readonly string _onKey;
            private readonly string _volumeKey;
            private bool _isOn;
            private float _volume;

            public event Action Changed;

            public VolumePreference(string key, float defaultVolume)
            {
                _onKey = key + ".On";
                _volumeKey = key + ".Volume";
                _isOn = PlayerPrefs.GetInt(_onKey, 1) == 1;
                _volume = Mathf.Clamp01(PlayerPrefs.GetFloat(_volumeKey, defaultVolume));
            }

            public float Level => _isOn ? _volume : 0f;

            public bool IsOn
            {
                get => _isOn;
                set
                {
                    if (_isOn == value)
                        return;

                    _isOn = value;
                    PlayerPrefs.SetInt(_onKey, value ? 1 : 0);
                    Changed?.Invoke();
                }
            }

            public float Volume
            {
                get => _volume;
                set
                {
                    float clamped = Mathf.Clamp01(value);
                    if (Mathf.Approximately(_volume, clamped))
                        return;

                    _volume = clamped;
                    PlayerPrefs.SetFloat(_volumeKey, clamped);
                    Changed?.Invoke();
                }
            }
        }

        private sealed class TrackPreference : ITrackSetting
        {
            private readonly string _key;
            private int _index;

            public event Action Changed;

            public TrackPreference(string key)
            {
                _key = key;
                _index = Mathf.Max(0, PlayerPrefs.GetInt(key, 0));
            }

            public int Index
            {
                get => _index;
                set
                {
                    if (_index == value)
                        return;

                    _index = value;
                    PlayerPrefs.SetInt(_key, value);
                    Changed?.Invoke();
                }
            }
        }
    }
}
