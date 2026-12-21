using Line98.Presentation;
using UnityEngine;

/// <summary>Plays sound effects. A clip left empty in the Inspector is simply silent.</summary>
public class SoundController : Singleton<SoundController>, IGameAudio
{
    [SerializeField] private AudioClip selectedClip;
    [SerializeField] private AudioClip impossibleClip;
    [SerializeField] private AudioClip movingClip;
    [SerializeField] private AudioClip explosionClip;
    [SerializeField] private AudioClip gameEndedClip;

    private AudioSource source;

    protected override void Awake(){
        base.Awake();
        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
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
