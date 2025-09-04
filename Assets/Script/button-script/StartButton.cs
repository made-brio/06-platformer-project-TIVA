using UnityEngine;
using UnityEngine.SceneManagement;

public class StartButton : MonoBehaviour
{
    // Replace with your in-game scene name
    public string sceneName = "GameScene";

    public void OnStartButtonPressed()
    {
        SceneManager.LoadScene(sceneName);
        if (sceneName=="Main-Menu")
        {
            AudioManager.Instance.SetLoseBGM(false);
        }
        else if (sceneName == "Scene-1")
        {
            AudioManager.Instance.SetLoseBGM(true);
        }
        else if (sceneName == "Scene-2")
        {
            AudioManager.Instance.SetLoseBGM(true);
        }

    }
}
