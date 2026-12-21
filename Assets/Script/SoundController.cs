using Line98.Presentation;
using UnityEngine;

/// <summary>Plays sound effects. A clip left empty in the Inspector is simply silent.</summary>
public class SoundController : Singleton<SoundController>, IGameAudio
{
    [SerializeField] private AudioClip selectedClip;
    [SerializeField] private AudioClip impossibleClip;
    [SerializeField] private AudioClip movingClip;
    [SerializeField] private AudioClip spawnClip;
    [SerializeField] private AudioClip explosionClip;
    [SerializeField] private AudioClip recordClip;
    [SerializeField] private AudioClip gameEndedClip;
    [SerializeField] private AudioClip undoClip;
    [SerializeField] private AudioClip buttonClip;

    private const float PreviewInterval = 0.15f;

    private AudioSource source;
    private IVolumeSetting volume;
    private float lastPreviewTime;

    protected override void Awake(){
        base.Awake();
        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
    }

    /// <summary>Follows a volume setting from now on.</summary>
    public void Bind(IVolumeSetting setting){
        Unbind();
        volume = setting;
        volume.Changed += OnVolumeChanged;
        source.volume = volume.Level;
    }

    private void OnDestroy(){
        Unbind();
    }

    private void Unbind(){
        if (volume != null)
            volume.Changed -= OnVolumeChanged;
    }

    private void OnVolumeChanged(){
        source.volume = volume.Level;

        // Lets the player hear the new level, without a burst of clicks while dragging.
        if (Time.unscaledTime - lastPreviewTime >= PreviewInterval){
            lastPreviewTime = Time.unscaledTime;
            PlaySelectedBallSound();
        }
    }

    public void PlaySelectedBallSound(){
        Play(selectedClip);
    }

    public void PlayImpossibleSelectedSound(){
        Play(impossibleClip);
    }

    public void PlayBallMovingSound(){
        Play(movingClip);
    }

    public void PlaySpawnSound(){
        Play(spawnClip);
    }

    public void PlayRecordSound(){
        Play(recordClip);
    }

    public void PlayUndoSound(){
        Play(undoClip);
    }

    public void PlayButtonSound(){
        Play(buttonClip);
    }

    public void PlayExplosionSound(){
        Play(explosionClip);
    }

    public void PlayGameEndedSound(){
        Play(gameEndedClip);
    }

    private void Play(AudioClip clip){
        if (clip != null)
            source.PlayOneShot(clip);
    }
}
