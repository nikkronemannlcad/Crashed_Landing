using UnityEngine;

public class UIManagerCalls : MonoBehaviour
{
    public void LoadMenu() 
    {
        GameManager.instance.LoadMenu(); 
    }
    public void LoadHubWorld() 
    { 
        GameManager.instance.LoadHubWorld(); 
    }
    public void LoadLevel1() 
    { 
        GameManager.instance.LoadLevel1(); 
    }
    public void LoadEndScreen() 
    { 
        GameManager.instance.LoadEndScreen(); 
    }
    public void QuitGame() 
    {
        GameManager.instance.QuitGame();
    }
}
