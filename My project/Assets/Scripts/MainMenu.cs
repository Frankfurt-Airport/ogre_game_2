using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenu : MonoBehaviour
{

    public string newGameScene;

    public void Play()
    {
        // clicking "Play" button on menu calls this method
        SceneManager.LoadScene(newGameScene);
    }

    public void Quit()
    {
        // clicking "Quit" button on menu calls this method
        Application.Quit();
    }
}
