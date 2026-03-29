using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Configuration")]
    public GameConfigSO gameConfig;

    [Header("Prefabs")]
    public GameObject goldBarPrefab;
    public GameObject mineralPrefab;
    public GameObject glassBottlePrefab;

    [Header("Ambient Audio")]
    [SerializeField] private AudioSource ambientSourceA;
    [SerializeField] private AudioSource ambientSourceB;
    private AudioSource _currentAmbientSource;
    [SerializeField] private AudioClip outsideSound;
    [SerializeField] private AudioClip insideSound;
    [SerializeField] private float crossfadeDuration = 1.5f;

    private AudioCrossfader _ambientCrossfader;
    private Coroutine _crossfadeCoroutine;

    private bool _enableFog = true;
    private float _fogDensity = 0.35f;

    public int TotalCash { get; private set; } = 0;

    public event Action<int> OnCashChanged;

    private void Awake()
    {
        Instance = this;
        if (transform.parent != null)
            transform.SetParent(null);
        IsMultiplayer = PlayerPrefs.GetInt("IsMultiplayer", 0) == 1;

        if (gameConfig != null)
            gameConfig.Initialize();

        InitializeAmbientAudio();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        AudioManager.OnMusicVolumeChanged += ApplyMusicVolume;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        AudioManager.OnMusicVolumeChanged -= ApplyMusicVolume;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyRenderSettings();
    }

    private void Start()
    {
        ApplyRenderSettings();
    }

    private void ApplyRenderSettings()
    {
        RenderSettings.fog = _enableFog;
        RenderSettings.fogColor = new Color(0.086f, 0.063f, 0.039f);
        RenderSettings.fogDensity = _fogDensity;
    }

    public void RecalculateCash()
    {
        int newTotal = PlayerManager.Instance != null
            ? PlayerManager.Instance.GetTotalInventoryValue()
            : 0;

        if (newTotal != TotalCash)
        {
            TotalCash = newTotal;
            OnCashChanged?.Invoke(TotalCash);
        }
    }

    public void AddCash(int amount)
    {
        TotalCash += amount;
        OnCashChanged?.Invoke(TotalCash);
    }

    public GameObject GetPrefab(ItemType itemType)
    {
        switch (itemType)
        {
            case ItemType.GoldBar:
                return goldBarPrefab;
            case ItemType.GoldenOres:
                return mineralPrefab;
            case ItemType.GlassBottle:
                return glassBottlePrefab;
            default:
                return null;
        }
    }

    private string GetPoolName(ItemType itemType)
    {
        return itemType.ToString();
    }

    public GameObject SpawnItem(ItemType itemType, Vector3 position, Quaternion rotation)
    {
        string poolName = GetPoolName(itemType);

        if (PoolManager.Instance != null)
        {
            GameObject pooled = PoolManager.Instance.Get(poolName, position, rotation);
            if (pooled != null)
                return pooled;
        }

        GameObject prefab = GetPrefab(itemType);
        if (prefab == null) return null;

        return Instantiate(prefab, position, rotation);
    }

    public void DespawnItem(ItemType itemType, GameObject obj)
    {
        if (obj == null) return;

        string poolName = GetPoolName(itemType);

        if (PoolManager.Instance != null)
        {
            PoolManager.Instance.Return(poolName, obj);
        }
        else
        {
            Destroy(obj);
        }
    }

    public void DespawnItem(GameObject obj)
    {
        if (obj == null) return;

        if (ItemLayerMapping.TryGetItemType(obj, out ItemType itemType))
        {
            DespawnItem(itemType, obj);
        }
        else
        {
            Destroy(obj);
        }
    }

    public bool IsMultiplayer { get; private set; }

    public void StartSinglePlayer()
    {
        IsMultiplayer = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene("GameScene");
    }

    public void StartMultiplayer()
    {
        IsMultiplayer = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene("GameScene");
    }

    public event Action<int, bool> OnGameEnd;

    public void EndGame(int lootValue)
    {
        PauseAndShowCursor();
        OnGameEnd?.Invoke(lootValue, true);
    }

    public void LoseGame()
    {
        PauseAndShowCursor();
        OnGameEnd?.Invoke(0, false);
    }

    private void PauseAndShowCursor()
    {
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (InputManager.Instance != null)
        {
            for (int i = 0; i < 2; i++)
                InputManager.Instance.SetPlayerInputActive(i, false);
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenuScene");
    }

    private void ApplyMusicVolume(float volume)
    {
        if (_currentAmbientSource != null)
            _currentAmbientSource.volume = volume;
    }

    private void InitializeAmbientAudio()
    {
        if (ambientSourceA == null || ambientSourceB == null) return;

        if (outsideSound != null) outsideSound.LoadAudioData();
        if (insideSound != null) insideSound.LoadAudioData();

        _ambientCrossfader = new AudioCrossfader(ambientSourceA, ambientSourceB, crossfadeDuration);
        _ambientCrossfader.Initialize(outsideSound);
        ambientSourceA.loop = true;
        ambientSourceB.loop = true;

        float musicVol = AudioManager.Instance != null ? AudioManager.Instance.MusicVolume : 1f;
        ambientSourceA.clip = outsideSound;
        ambientSourceA.volume = musicVol;
        ambientSourceA.Play();

        ambientSourceB.clip = insideSound;
        ambientSourceB.volume = 0f;

        _currentAmbientSource = ambientSourceA;
    }

    public void SetInsideAmbient()
    {
        CrossfadeTo(insideSound);
    }

    public void SetOutsideAmbient()
    {
        CrossfadeTo(outsideSound);
    }

    private void CrossfadeTo(AudioClip newClip)
    {
        if (_ambientCrossfader == null) return;

        if (_crossfadeCoroutine != null)
            StopCoroutine(_crossfadeCoroutine);

        _crossfadeCoroutine = StartCoroutine(_ambientCrossfader.CrossfadeTo(newClip));
    }

    private IEnumerator CrossfadeCoroutine(AudioClip newClip)
    {
        AudioSource fadeOutSource = _currentAmbientSource;
        AudioSource fadeInSource = (_currentAmbientSource == ambientSourceA) ? ambientSourceB : ambientSourceA;

        fadeInSource.clip = newClip;
        fadeInSource.volume = 0f;
        fadeInSource.Play();

        float elapsed = 0f;
        float startVolume = fadeOutSource.volume;

        while (elapsed < crossfadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / crossfadeDuration;

            fadeOutSource.volume = Mathf.Lerp(startVolume, 0f, t);
            fadeInSource.volume = Mathf.Lerp(0f, 1f, t);

            yield return null;
        }

        float musicVol = AudioManager.Instance != null ? AudioManager.Instance.MusicVolume : 1f;
        fadeOutSource.Stop();
        fadeOutSource.volume = 0f;
        fadeInSource.volume = musicVol;

        _currentAmbientSource = fadeInSource;
        _crossfadeCoroutine = null;
    }
}
