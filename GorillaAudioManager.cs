
using UnityEngine;

public class GorillaAudioManager : MonoBehaviour
{
    [Header("Audio Clips")]
    public AudioClip jumpSound;
    public AudioClip landSound;
    public AudioClip movementSound;
    public AudioClip forestAmbience;

    private AudioSource source;
    private AudioSource ambienceSource;

    void Awake()
    {
        source = gameObject.AddComponent<AudioSource>();
        ambienceSource = gameObject.AddComponent<AudioSource>();

        source.playOnAwake = false;

        ambienceSource.loop = true;
        ambienceSource.playOnAwake = false;
        ambienceSource.volume = 0.35f;
    }

    void Start()
    {
        if (forestAmbience != null)
        {
            ambienceSource.clip = forestAmbience;
            ambienceSource.Play();
        }
    }

    public void PlayJump()
    {
        PlaySound(jumpSound);
    }

    public void PlayLand()
    {
        PlaySound(landSound);
    }

    public void PlayMovement()
    {
        if (movementSound != null && !source.isPlaying)
        {
            source.clip = movementSound;
            source.loop = true;
            source.Play();
        }
    }

    public void StopMovement()
    {
        source.Stop();
        source.loop = false;
    }

    void PlaySound(AudioClip clip)
    {
        if (clip != null)
            source.PlayOneShot(clip);
    }
}
