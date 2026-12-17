using UnityEngine;

public class UIManagerCalls : MonoBehaviour
{   
    /// <summary>
    /// script that calls from the instantiated game manager
    /// </summary>
 
    public void LoadMenu() 
    {
        GameManager.instance.LoadMenu();
        Time.timeScale = 1;
    }
    public void LoadHubWorld() 
    {
        GameManager.instance.LoadHubWorld();
        Time.timeScale = 1;
    }
    public void LoadLevel1() 
    {
        GameManager.instance.LoadLevel1();
        Time.timeScale = 1;
    }
    public void LoadEndScreen() 
    {
        GameManager.instance.LoadEndScreen();
        Time.timeScale = 1;
    }
    public void QuitGame() 
    {
        GameManager.instance.QuitGame();
        Time.timeScale = 1;
    }
}
