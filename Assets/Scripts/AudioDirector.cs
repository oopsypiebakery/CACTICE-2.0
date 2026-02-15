using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioDirector : MonoBehaviour
{
    public static AudioDirector Instance { get; private set; }

    [Header("Audio Sources (assign 2 AudioSources here)")]
    public AudioSource musicA;
    public AudioSource musicB;

    [Header("Music Clips")]
    public AudioClip overworldLoop;
    public AudioClip minigameLoop;

    [Header("Stingers (optional)")]
    public AudioClip winStinger;
    public AudioClip loseStinger;

    [Header("Mix Settings")]
    [Range(0f, 1f)] public float baseMusicVolume = 0.35f;
    public float crossfadeSeconds = 0.75f;

    [Header("Scene Names")]
    public string overworldSceneName = "Overworld";
    public string snowballMinigameSceneName = "Cactice_SnowballArena_Scene";

    AudioSource active;
    AudioSource inactive;

    Coroutine fadeRoutine;
    bool inStinger;

    void Awake()
    {
        // Singleton
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Auto-grab AudioSources if you forgot to assign them
        if (musicA == null || musicB == null)
        {
            var sources = GetComponents<AudioSource>();
            if (sources.Length >= 2)
            {
                musicA = sources[0];
                musicB = sources[1];
            }
        }

        active = musicA;
        inactive = musicB;

        // Safety: configure sources
        SetupSource(musicA);
        SetupSource(musicB);

        // Listen for scene changes so music swaps automatically
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        if (Instance == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Start()
    {
        // Play correct music immediately for the current scene
        OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    void SetupSource(AudioSource s)
    {
        if (s == null) return;
        s.playOnAwake = false;
        s.loop = true;
        s.spatialBlend = 0f; // 2D
        s.volume = 0f;
        s.Stop();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (inStinger) return;

        string sceneName = scene.name;

        // Overworld
        if (sceneName == overworldSceneName)
        {
            PlayLoop(overworldLoop);
            return;
        }

        // Minigame (Snowball arena)
        if (sceneName == snowballMinigameSceneName)
        {
            PlayLoop(minigameLoop);
            return;
        }

        // Any other scene = default to minigame loop
        PlayLoop(minigameLoop);
    }

    public void PlayLoop(AudioClip clip)
    {
        if (clip == null) return;

        // If already playing this exact clip, do nothing
        if (active != null && active.isPlaying && active.clip == clip)
            return;

        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        fadeRoutine = StartCoroutine(CrossfadeTo(clip, baseMusicVolume, crossfadeSeconds));
    }

    IEnumerator CrossfadeTo(AudioClip newClip, float targetVol, float seconds)
    {
        if (active == null || inactive == null) yield break;

        // Start inactive on new music
        inactive.Stop();
        inactive.clip = newClip;
        inactive.loop = true;
        inactive.volume = 0f;
        inactive.Play();

        float t = 0f;
        float startActiveVol = active.volume;

        while (t < seconds)
        {
            t += Time.unscaledDeltaTime;
            float u = Mathf.Clamp01(t / seconds);

            active.volume = Mathf.Lerp(startActiveVol, 0f, u);
            inactive.volume = Mathf.Lerp(0f, targetVol, u);

            yield return null;
        }

        // Finish
        active.volume = 0f;
        active.Stop();
        inactive.volume = targetVol;

        // Swap
        var temp = active;
        active = inactive;
        inactive = temp;

        fadeRoutine = null;
    }

    // Optional: win/lose stingers
    public void PlayWinStinger()
    {
        if (winStinger == null) return;
        StartCoroutine(PlayStinger(winStinger));
    }

    public void PlayLoseStinger()
    {
        if (loseStinger == null) return;
        StartCoroutine(PlayStinger(loseStinger));
    }

    IEnumerator PlayStinger(AudioClip stinger)
    {
        if (active == null || inactive == null) yield break;

        inStinger = true;

        // Fade out music quickly
        yield return FadeOutActive(0.25f);

        // Play stinger as one-shot
        inactive.Stop();
        inactive.loop = false;
        inactive.volume = baseMusicVolume;
        inactive.PlayOneShot(stinger);

        yield return new WaitForSecondsRealtime(stinger.length);

        inStinger = false;

        // Resume correct loop for current scene
        OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    IEnumerator FadeOutActive(float seconds)
    {
        float t = 0f;
        float startVol = active.volume;

        while (t < seconds)
        {
            t += Time.unscaledDeltaTime;
            float u = Mathf.Clamp01(t / seconds);
            active.volume = Mathf.Lerp(startVol, 0f, u);
            yield return null;
        }

        active.volume = 0f;
        active.Stop();
    }
}
