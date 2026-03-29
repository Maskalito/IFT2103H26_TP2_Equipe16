using UnityEngine.SceneManagement;

public static class SceneLoader
{
    public static string NextSceneToLoad { get; private set; } = "MainMenuScene";

    public static void LoadScene(string sceneName)
    {
        NextSceneToLoad = sceneName;
        SceneManager.LoadScene("LoadingScene");
    }
}
