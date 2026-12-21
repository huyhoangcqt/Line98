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

    private const string MutedKey = "Line98.Muted";

    private AudioSource source;

    public bool IsMuted => source.mute;

    protected override void Awake(){
        base.Awake();
        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.mute = PlayerPrefs.GetInt(MutedKey, 0) == 1;
    }

    public void ToggleMute(){
        source.mute = !source.mute;
        PlayerPrefs.SetInt(MutedKey, source.mute ? 1 : 0);
        PlayerPrefs.Save();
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
