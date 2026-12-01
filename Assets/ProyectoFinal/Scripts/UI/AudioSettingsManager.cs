using UnityEngine;

/// <summary>
/// Gestiona los volúmenes de música y efectos, guardándolos en PlayerPrefs.
/// La música usa un AudioSource propio y los SFX escalan los AudioSource de la escena.
/// </summary>
public class AudioSettingsManager : MonoBehaviour
{
    public AudioSource musicSource;

    public float MusicVolume { get; private set; } = 0.8f;
    public float SfxVolume { get; private set; } = 0.8f;

    AudioSource[] sfxSources;
    float[] sfxBaseVolumes;

    void Awake()
    {
        LoadSettings();
        EnsureMusicSource();
    }

    void Start()
    {
        CacheSfxSources();
        ApplyVolumes();
    }

    void OnDisable()
    {
        PlayerPrefs.Save();
    }

    public void SetMusicVolume(float value)
    {
        MusicVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat("MusicVolume", MusicVolume);
        PlayerPrefs.Save();
        ApplyMusicVolume();
    }

    public void SetSfxVolume(float value)
    {
        SfxVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat("SfxVolume", SfxVolume);
        PlayerPrefs.Save();
        ApplySfxVolume();
    }

    void LoadSettings()
    {
        MusicVolume = Mathf.Clamp01(PlayerPrefs.GetFloat("MusicVolume", 0.8f));
        SfxVolume = Mathf.Clamp01(PlayerPrefs.GetFloat("SfxVolume", 0.8f));
    }

    void EnsureMusicSource()
    {
        if (musicSource == null)
        {
            musicSource = GetComponent<AudioSource>();
            if (musicSource == null)
                musicSource = gameObject.AddComponent<AudioSource>();
        }

        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.spatialBlend = 0.0f;

        if (musicSource.clip != null && !musicSource.isPlaying)
            musicSource.Play();
    }

    void CacheSfxSources()
    {
        AudioSource[] allSources = FindObjectsByType<AudioSource>(
            FindObjectsInactive.Include, FindObjectsSortMode.None);

        int count = 0;
        for (int i = 0; i < allSources.Length; i++)
        {
            if (allSources[i] != null && allSources[i] != musicSource)
                count++;
        }

        sfxSources = new AudioSource[count];
        sfxBaseVolumes = new float[count];

        int index = 0;
        for (int i = 0; i < allSources.Length; i++)
        {
            AudioSource source = allSources[i];
            if (source == null || source == musicSource)
                continue;

            sfxSources[index] = source;
            sfxBaseVolumes[index] = source.volume;
            index++;
        }
    }

    void ApplyVolumes()
    {
        ApplyMusicVolume();
        ApplySfxVolume();
    }

    void ApplyMusicVolume()
    {
        if (musicSource != null)
            musicSource.volume = MusicVolume;
    }

    void ApplySfxVolume()
    {
        if (sfxSources == null || sfxBaseVolumes == null)
            return;

        for (int i = 0; i < sfxSources.Length; i++)
        {
            if (sfxSources[i] != null)
                sfxSources[i].volume = sfxBaseVolumes[i] * SfxVolume;
        }
    }
}
