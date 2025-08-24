using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    [System.Serializable]
    public class MusicTrack
    {
        public string name;
        public AudioClip clip;
        [Range(0f, 1f)]
        public float volume = 1f;
    }

    [HideInInspector]
    public bool isAnyMusicPlaying = false;

    [Header("Music Tracks")]
    public MusicTrack[] musicTracks;

    [Header("Crossfade Settings")]
    public float fadeDuration = 2f;
    public float defaultVolume = 0.7f;

    [SerializeField]
    private AudioSource[] audioSources;

    private Dictionary<string, AudioClip> trackDictionary;
    private Coroutine currentFadeCoroutine;

    void Awake()
    {
        InitializeAudioSources();
        BuildTrackDictionary();
    }

    void InitializeAudioSources()
    {
        // ایجاد دو AudioSource برای crossfade

        for (int i = 0; i < audioSources.Length; i++)
        {
            audioSources[i].loop = true;
            audioSources[i].volume = 0f;
            audioSources[i].playOnAwake = false;
        }
    }

    void BuildTrackDictionary()
    {
        trackDictionary = new Dictionary<string, AudioClip>();
        foreach (var track in musicTracks)
        {
            if (track.clip != null && !string.IsNullOrEmpty(track.name))
            {
                trackDictionary[track.name] = track.clip;
            }
        }
    }

    /// <summary>
    /// پخش یک موسیقی با fade in
    /// </summary>
    public void PlayMusic(string trackName)
    {
        if (!trackDictionary.ContainsKey(trackName))
        {
            Debug.LogWarning($"Track '{trackName}' not found!");
            return;
        }

        AudioClip clipToPlay = trackDictionary[trackName];

        if (currentFadeCoroutine != null)
        {
            StopCoroutine(currentFadeCoroutine);
        }

        currentFadeCoroutine = StartCoroutine(CrossFadeToNewTrack(clipToPlay));
    }

    /// <summary>
    /// انتقال نرم بین موسیقی‌ها
    /// </summary>
    private IEnumerator CrossFadeToNewTrack(AudioClip newClip)
    {
        AudioSource activeSource = GetActiveAudioSource();
        AudioSource newSource = GetInactiveAudioSource();

        // اگر هیچ موسیقی در حال پخش نیست، مستقیماً موسیقی جدید را پخش کن
        if (!isAnyMusicPlaying)
        {
            newSource.clip = newClip;
            newSource.volume = defaultVolume;
            newSource.Play();
            isAnyMusicPlaying = true;
            yield break;
        }

        // تنظیم موسیقی جدید
        newSource.clip = newClip;
        newSource.Play();

        float timer = 0f;
        float originalActiveVolume = activeSource.volume;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float progress = timer / fadeDuration;

            // کاهش ولوم منبع فعال
            activeSource.volume = Mathf.Lerp(originalActiveVolume, 0f, progress);

            // افزایش ولوم منبع جدید
            newSource.volume = Mathf.Lerp(0f, defaultVolume, progress);

            yield return null;
        }

        // توقف کامل منبع قدیمی
        activeSource.Stop();
        activeSource.volume = 0f;
        newSource.volume = defaultVolume;
    }

    /// <summary>
    /// توقف همه موسیقی‌ها با fade out
    /// </summary>
    public void StopAllMusic()
    {
        if (currentFadeCoroutine != null)
        {
            StopCoroutine(currentFadeCoroutine);
        }

        currentFadeCoroutine = StartCoroutine(FadeOutAllMusic());
    }

    private IEnumerator FadeOutAllMusic()
    {
        if (!isAnyMusicPlaying)
            yield break;

        float timer = 0f;
        Dictionary<AudioSource, float> originalVolumes = new Dictionary<AudioSource, float>();

        // ذخیره ولوم اولیه
        foreach (var source in audioSources)
        {
            if (source.isPlaying)
            {
                originalVolumes[source] = source.volume;
            }
        }

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float progress = timer / fadeDuration;

            // کاهش تدریجی ولوم همه منابع
            foreach (var source in originalVolumes.Keys)
            {
                source.volume = Mathf.Lerp(originalVolumes[source], 0f, progress);
            }

            yield return null;
        }

        // توقف همه منابع
        foreach (var source in originalVolumes.Keys)
        {
            source.Stop();
            source.volume = 0f;
        }

        isAnyMusicPlaying = false;
    }

    /// <summary>
    /// تغییر ولوم همه موسیقی‌ها
    /// </summary>
    public void SetGlobalVolume(float volume)
    {
        defaultVolume = Mathf.Clamp01(volume);

        foreach (var source in audioSources)
        {
            if (source.isPlaying)
            {
                source.volume = defaultVolume;
            }
        }
    }

    /// <summary>
    /// توقف موسیقی خاص
    /// </summary>
    public void StopMusic(string trackName)
    {
        foreach (var source in audioSources)
        {
            if (source.isPlaying && source.clip != null &&
                source.clip.name == trackName)
            {
                StartCoroutine(FadeOutSingle(source));
                return;
            }
        }
    }

    private IEnumerator FadeOutSingle(AudioSource source)
    {
        float timer = 0f;
        float originalVolume = source.volume;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float progress = timer / fadeDuration;
            source.volume = Mathf.Lerp(originalVolume, 0f, progress);
            yield return null;
        }

        source.Stop();
        source.volume = 0f;

        // بررسی کنید آیا هنوز موسیقی دیگری در حال پخش است
        isAnyMusicPlaying = CheckIfAnyMusicIsPlaying();
    }

    /// <summary>
    /// پخش موسیقی با ولوم مشخص
    /// </summary>
    public void PlayMusicWithVolume(string trackName, float volume)
    {
        if (!trackDictionary.ContainsKey(trackName))
        {
            Debug.LogWarning($"Track '{trackName}' not found!");
            return;
        }

        AudioClip clipToPlay = trackDictionary[trackName];

        if (currentFadeCoroutine != null)
        {
            StopCoroutine(currentFadeCoroutine);
        }

        currentFadeCoroutine = StartCoroutine(CrossFadeToNewTrackWithVolume(clipToPlay, volume));
    }

    private IEnumerator CrossFadeToNewTrackWithVolume(AudioClip newClip, float targetVolume)
    {
        AudioSource activeSource = GetActiveAudioSource();
        AudioSource newSource = GetInactiveAudioSource();

        // اگر هیچ موسیقی در حال پخش نیست، مستقیماً موسیقی جدید را پخش کن
        if (!isAnyMusicPlaying)
        {
            newSource.clip = newClip;
            newSource.volume = targetVolume;
            newSource.Play();
            isAnyMusicPlaying = true;
            yield break;
        }

        newSource.clip = newClip;
        newSource.Play();

        float timer = 0f;
        float originalVolume = activeSource.volume;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float progress = timer / fadeDuration;

            activeSource.volume = Mathf.Lerp(originalVolume, 0f, progress);
            newSource.volume = Mathf.Lerp(0f, targetVolume, progress);

            yield return null;
        }

        activeSource.Stop();
        activeSource.volume = 0f;
        newSource.volume = targetVolume;
    }

    // Helper methods
    private AudioSource GetActiveAudioSource()
    {
        foreach (var source in audioSources)
        {
            if (source.isPlaying && source.volume > 0.01f)
            {
                return source;
            }
        }
        return audioSources[0];
    }

    private AudioSource GetInactiveAudioSource()
    {
        foreach (var source in audioSources)
        {
            if (!source.isPlaying || source.volume < 0.01f)
            {
                return source;
            }
        }
        return audioSources[1];
    }

    private bool CheckIfAnyMusicIsPlaying()
    {
        foreach (var source in audioSources)
        {
            if (source.isPlaying && source.volume > 0.01f)
            {
                return true;
            }
        }
        return false;
    }

    // برای دیباگ و تست
    [ContextMenu("Test Play Main Theme")]
    void TestPlayMainTheme()
    {
        if (musicTracks.Length > 0)
        {
            PlayMusic(musicTracks[0].name);
        }
    }

    [ContextMenu("Test Stop All")]
    void TestStopAll()
    {
        StopAllMusic();
    }

    [ContextMenu("Check Music Status")]
    void CheckMusicStatus()
    {
        Debug.Log($"Is any music playing: {isAnyMusicPlaying}");
        for (int i = 0; i < audioSources.Length; i++)
        {
            Debug.Log($"Source {i}: Playing={audioSources[i].isPlaying}, Volume={audioSources[i].volume}, Clip={audioSources[i].clip?.name}");
        }
    }
}