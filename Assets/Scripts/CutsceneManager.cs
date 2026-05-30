using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class CutsceneManager : MonoBehaviour
{
    [Header("Video Settings")]
    public VideoPlayer currentVideo;

    [Header("Scene Settings")]
    [Tooltip("Video bitince veya Skip'e basılınca gidilecek sahnenin adını tam olarak yazın")]
    public string nextSceneName = "Game";

    void Start()
    {
        if (currentVideo != null)
        {
            currentVideo.loopPointReached += OnVideoEnded;
        }
    }
    void OnVideoEnded(VideoPlayer vp)
    {
        SkipVideo();
    }

    public void SkipVideo()
    {
        Debug.Log("Video bitti veya geçildi! Yeni sahne yükleniyor: " + nextSceneName);
        SceneManager.LoadScene("Game");
    }
}