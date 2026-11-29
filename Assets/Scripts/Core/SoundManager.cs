using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [SerializeField] private AudioSource source;
    [SerializeField] private AudioSource laserSource;

    public AudioClip click;
    public AudioClip drop;
    public AudioClip open;
    public AudioClip close;
    public AudioClip place;
    public AudioClip remove;
    public AudioClip pickUp;
    public AudioClip craft;
    public AudioClip error;
    public AudioClip type;
    public AudioClip mission;
    public AudioClip[] mine;
    public AudioClip[] glitch;

    private void Awake()
    {
        Instance = this;
    }

    public void Play(AudioClip clip, float volume = 1f)
    {
        source.PlayOneShot(clip, volume);
    }

    public void PlayRandom(AudioClip[] clips, float volume = 1f)
    {
        source.PlayOneShot(clips[Random.Range(0, clips.Length)], volume);
    }

    public void SetLaser(bool on)
    {
        if (on && !laserSource.isPlaying) laserSource.Play();
        if (!on && laserSource.isPlaying) laserSource.Stop();
    }
}
