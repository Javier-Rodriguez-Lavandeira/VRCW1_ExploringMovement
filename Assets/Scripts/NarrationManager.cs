using UnityEngine;
using UnityEngine.Audio;

public class NarrationManager : MonoBehaviour
{
    public AudioSource source;

    [Header("Audio Clips")]
    public AudioClip tutorialClip1;
    public AudioClip tutorialClip2;
    public AudioClip endClip;

    private AudioClip currentClip;

    private void Start()
    {
        PlayClip(tutorialClip1);
    }

    void PlayClip(AudioClip clip)
    {
        if (source.clip == clip)
            return;

        source.Stop();
        source.clip = clip;
        source.Play();

        currentClip = clip;
    }

    public void PlaySecondNarrative()
    {
        PlayClip(tutorialClip2);
    }

    public void PlayEndClip()
    {
        PlayClip(endClip);
    }

    public void StopNarration()
    {
        source.Stop();
    }
}
