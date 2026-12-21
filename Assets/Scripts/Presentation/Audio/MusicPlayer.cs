using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Line98.Presentation
{
    [Serializable]
    public sealed class MusicTrack
    {
        [SerializeField] private string title;
        [SerializeField] private AudioClip clip;

        public string Title => title;
        public AudioClip Clip => clip;
    }

    /// <summary>
    /// Loops the chosen background track and fades between tracks.
    /// Observes the settings, so nobody has to tell it when a value changes.
    /// </summary>
    public sealed class MusicPlayer : MonoBehaviour, IMusicLibrary
    {
        [SerializeField] private MusicTrack[] tracks = new MusicTrack[0];

        [Tooltip("Keeps music below the sound effects when both sliders are at 100%.")]
        [SerializeField, Range(0f, 1f)] private float masterVolume = 0.55f;
        [SerializeField, Min(0.01f)] private float fadeSeconds = 0.5f;

        private AudioSource _source;
        private IVolumeSetting _volume;
        private ITrackSetting _track;
        private float _fade;
        private Coroutine _switchRoutine;

        public IReadOnlyList<string> TrackTitles
        {
            get
            {
                var titles = new List<string>(tracks.Length);
                foreach (MusicTrack track in tracks)
                    titles.Add(track.Title);
                return titles;
            }
        }

        private void Awake()
        {
            _source = gameObject.AddComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.loop = true;
            _source.volume = 0f;
            _source.priority = 0;
        }

        public void Bind(IVolumeSetting volume, ITrackSetting track)
        {
            Unbind();

            _volume = volume;
            _track = track;
            _volume.Changed += ApplyVolume;
            _track.Changed += PlaySelectedTrack;

            PlaySelectedTrack();
        }

        private void OnDestroy()
        {
            Unbind();
        }

        private void Unbind()
        {
            if (_volume != null)
                _volume.Changed -= ApplyVolume;
            if (_track != null)
                _track.Changed -= PlaySelectedTrack;
        }

        private void PlaySelectedTrack()
        {
            if (tracks.Length == 0)
                return;

            // A saved index may be too large after tracks were removed.
            AudioClip clip = tracks[Mathf.Clamp(_track.Index, 0, tracks.Length - 1)].Clip;

            if (_switchRoutine != null)
                StopCoroutine(_switchRoutine);
            _switchRoutine = StartCoroutine(SwitchTo(clip));
        }

        private IEnumerator SwitchTo(AudioClip clip)
        {
            if (_source.clip != clip)
            {
                if (_source.isPlaying)
                    yield return FadeTo(0f);

                _source.Stop();
                _source.clip = clip;
                if (clip != null)
                    _source.Play();
            }

            yield return FadeTo(1f);
            _switchRoutine = null;
        }

        private IEnumerator FadeTo(float target)
        {
            while (!Mathf.Approximately(_fade, target))
            {
                _fade = Mathf.MoveTowards(_fade, target, Time.unscaledDeltaTime / fadeSeconds);
                ApplyVolume();
                yield return null;
            }
        }

        private void ApplyVolume()
        {
            _source.volume = _volume.Level * masterVolume * _fade;
        }
    }
}
