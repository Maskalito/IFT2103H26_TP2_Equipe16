using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

[RequireComponent(typeof(RawImage))]
public class VideoBackground : MonoBehaviour
{
    public VideoClip videoClip;
    public bool loop = true;
    public float volume;

    private VideoPlayer _videoPlayer;
    private RawImage _rawImage;
    private RenderTexture _renderTexture;

    void Start()
    {
        _rawImage = GetComponent<RawImage>();
        _rawImage.texture = null;

        _renderTexture = new RenderTexture(1920, 1080, 0);
        _renderTexture.Create();

        _videoPlayer = gameObject.AddComponent<VideoPlayer>();
        _videoPlayer.playOnAwake = false;
        _videoPlayer.clip = videoClip;
        _videoPlayer.isLooping = loop;
        _videoPlayer.renderMode = VideoRenderMode.RenderTexture;
        _videoPlayer.targetTexture = _renderTexture;
        _videoPlayer.audioOutputMode = VideoAudioOutputMode.Direct;
        _videoPlayer.SetDirectAudioVolume(0, volume);
        _videoPlayer.prepareCompleted += OnVideoPrepared;
        _videoPlayer.Prepare();
    }

    private void OnVideoPrepared(VideoPlayer source)
    {
        _rawImage.texture = _renderTexture;
        _rawImage.color = Color.white;
        _videoPlayer.Play();
    }

    void OnDestroy()
    {
        if (_renderTexture != null)
        {
            _renderTexture.Release();
            Destroy(_renderTexture);
        }
    }
}
