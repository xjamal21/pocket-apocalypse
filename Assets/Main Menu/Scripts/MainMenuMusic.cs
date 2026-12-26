using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class MainMenuMusic : MonoBehaviour
{
    public static MainMenuMusic Instance { get; private set; }

    [Header("Scenes Where Music Should Stop")]
    [SerializeField] private string[] stopInScenes = { "Gameplay", "GameContent", "TrainingArena", "TestingArena" };

    [Header("Fade Out")]
    [SerializeField, Min(0f)] private float fadeOutDuration = 0.75f;

    private AudioSource audioSource;
    private Coroutine fadeRoutine;
    private bool isFadingOut;
    private float initialVolume = 1f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        audioSource.loop = true;
        initialVolume = audioSource.volume > 0f ? audioSource.volume : 1f;

        if (!audioSource.isPlaying)
            audioSource.Play();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!ShouldStopInScene(scene.name) || isFadingOut)
            return;

        isFadingOut = true;

        if (Instance == this)
            Instance = null;

        if (fadeOutDuration <= 0f || audioSource == null || !audioSource.isPlaying)
        {
            Destroy(gameObject);
            return;
        }

        fadeRoutine = StartCoroutine(FadeOutAndDestroy());
    }

    private IEnumerator FadeOutAndDestroy()
    {
        float startVolume = audioSource.volume;
        float elapsed = 0f;

        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / fadeOutDuration);
            audioSource.volume = Mathf.Lerp(startVolume, 0f, t);
            yield return null;
        }

        audioSource.volume = 0f;
        audioSource.Stop();
        Destroy(gameObject);
    }

    private bool ShouldStopInScene(string sceneName)
    {
        if (stopInScenes == null)
            return false;

        for (int i = 0; i < stopInScenes.Length; i++)
        {
            if (!string.IsNullOrWhiteSpace(stopInScenes[i]) && string.Equals(stopInScenes[i].Trim(), sceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    private void OnDestroy()
    {
        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        if (Instance == this)
            Instance = null;
    }
}