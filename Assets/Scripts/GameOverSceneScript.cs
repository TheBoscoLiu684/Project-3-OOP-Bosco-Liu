using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverSceneScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void PressRetry()
    {
        SceneManager.LoadScene("Game");
    }
    public void PressQuit()
    {
        Application.Quit();
    }
}
