using UnityEngine;


public class AudioManager : MonoBehaviour
{
    [Header("Audio Source")]
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource SFXSource;

    [Header("Audio Clip")]
    public AudioClip background_play;
    public AudioClip background_end;
    public AudioClip click;
    public AudioClip death;
    public AudioClip explosion;
    public AudioClip shoot;
    public AudioClip drop;
    public AudioClip liveup;

    private void Start()
    {
        musicSource.clip = background_play;
        musicSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        SFXSource.PlayOneShot(clip);
    }
    public void PlayMusic(AudioClip music)
    {
        musicSource.clip = music;
        musicSource.Play();
    }
    public void PauseMusic()
    {
        musicSource.Pause();
    }
    public void ContinueMusic()
    {
        musicSource.UnPause();
    }
}
