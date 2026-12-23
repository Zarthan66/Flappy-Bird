using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using static Unity.VisualScripting.Member;

[RequireComponent(typeof(AudioSource))]
public class AudioFader : MonoBehaviour
{
    public enum FadeType { FadeIn, FadeOut, None}

    [SerializeField] float fadeDuration = 3f; // seconds
    [SerializeField] FadeType fadeOnStart = FadeType.FadeIn;
    [SerializeField] bool StopOnFadeOut = false;
    AudioSource source;
    float normalVolume;
    Coroutine currentFade;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        normalVolume = source.volume;
    }


    void Start()
    {
        if (fadeOnStart == FadeType.FadeIn)
            FadeIn();
        else if (fadeOnStart == FadeType.FadeOut)
            FadeOut();

    }

    void FadeIn()
    {
        source.volume = 0f;
        source.Play();
        FadeTo(normalVolume);
    }

    void FadeOut()
    {
        FadeTo(0f);  
    }   

    void FadeTo(float targetVolume)
    {
        if (currentFade != null)
            StopCoroutine(currentFade);
        currentFade = StartCoroutine(FadeRoutine(targetVolume, StopOnFadeOut));
    }

    IEnumerator FadeRoutine(float targetVolume, bool stopOnComplete = false)
    {
        float startVolume = source.volume;

        for (float t = 0f; t < fadeDuration; t += Time.deltaTime)
        {
            source.volume = Mathf.Lerp(startVolume, targetVolume, t / fadeDuration);
            yield return null;
        }

        source.volume = targetVolume;
        if (stopOnComplete)
            source.Stop();
    }
}



