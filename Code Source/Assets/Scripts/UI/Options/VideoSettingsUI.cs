using UnityEngine;
using UnityEngine.UI;

public class VideoSettingsUI : MonoBehaviour
{
    [Header("UI")]
    public Toggle fullscreenToggle;

    private const string FULLSCREEN_KEY = "VideoFullscreen";

    private bool _loading;

    private void OnEnable()
    {
        _loading = true;
        bool saved = PlayerPrefs.GetInt(FULLSCREEN_KEY, Screen.fullScreen ? 1 : 0) == 1;
        fullscreenToggle.isOn = saved;
        ApplyFullscreen(saved);
        _loading = false;

        fullscreenToggle.onValueChanged.AddListener(OnFullscreenChanged);
    }

    private void OnDisable()
    {
        fullscreenToggle.onValueChanged.RemoveListener(OnFullscreenChanged);
    }

    private void OnFullscreenChanged(bool isFullscreen)
    {
        if (_loading) return;
        ApplyFullscreen(isFullscreen);
        PlayerPrefs.SetInt(FULLSCREEN_KEY, isFullscreen ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void ApplyFullscreen(bool isFullscreen)
    {
        if (isFullscreen)
        {
            Resolution native = Screen.currentResolution;
            Screen.SetResolution(native.width, native.height, FullScreenMode.ExclusiveFullScreen);
        }
        else
        {
            Resolution native = Screen.currentResolution;
            int w = Mathf.RoundToInt(native.width * 0.75f);
            int h = Mathf.RoundToInt(native.height * 0.75f);
            Screen.SetResolution(w, h, FullScreenMode.Windowed);
        }
    }
}
