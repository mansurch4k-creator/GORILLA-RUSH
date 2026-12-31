
using UnityEngine;

public class GorillaAudioManager : MonoBehaviour
{
    [Header("Audio Clips")]
    public AudioClip jumpSound;
    public AudioClip landSound;
    public AudioClip movementSound;
    public AudioClip forestAmbience;

    [Header("Volume")]
    [Range(0f, 1f)]
    public float effectsVolume = 1f;

    [Range(0f, 1f)]
    public float ambienceVolume = 0.35f;

    private AudioSource effectsSource;
    private AudioSource movementSource;
    private AudioSource ambienceSource;

    void Awake()
    {
        effectsSource = gameObject.AddComponent<AudioSource>();
        movementSource = gameObject.AddComponent<AudioSource>();
        ambienceSource = gameObject.AddComponent<AudioSource>();

        effectsSource.playOnAwake = false;

        movementSource.playOnAwake = false;
        movementSource.loop = true;

        ambienceSource.playOnAwake = false;
        ambienceSource.loop = true;
    }

    void Start()
    {
        ambienceSource.volume = ambienceVolume;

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
        if (movementSound == null || movementSource.isPlaying)
            return;

        movementSource.clip = movementSound;
        movementSource.volume = effectsVolume;
        movementSource.Play();
    }

    public void StopMovement()
    {
        movementSource.Stop();
    }

    void PlaySound(AudioClip clip)
    {
        if (clip != null)
            effectsSource.PlayOneShot(clip, effectsVolume);
    }

    public void SetAmbienceVolume(float volume)
    {
        ambienceVolume = Mathf.Clamp01(volume);
        ambienceSource.volume = ambienceVolume;
    }

    public void StopAmbience()
    {
        ambienceSource.Stop();
    }
}
