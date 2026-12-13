using UnityEngine;
using UnityEngine.SceneManagement;

public class EndGameController : MonoBehaviour
{
    /// <summary>
    /// This script will be in scene but called from other things throughout the scene to either quit the game and operate win screen/lose screen buttons
    /// </summary>

    private void Start()
    {
    }

    void Update()
    {
        //to quit the game whenever
        if (Input.GetKeyDown(KeyCode.Escape) || (Input.GetKeyDown(KeyCode.Tab)))
        {
            Quit();
        }
    }

    public void NextLevel()
    {
        GameManager.instance.LoadEndScreen();
    }

    public void Quit()
    {
        Application.Quit();
        Debug.Log("Quit game button pressed");
    }
}
