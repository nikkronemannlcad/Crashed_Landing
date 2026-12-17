using UnityEngine;

public class PauseController : MonoBehaviour
{
    [SerializeField] private GameObject pauseScreen;
    private bool isActive = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!isActive)
            {
                Pause();
            } else
            {
                Resume();
            }
        }
        
    }

    private void OnApplicationFocus(bool focus)
    {
        if (!focus)
        {
            Pause();
        }
    }

    public void Pause()
    {
        isActive = true;
        pauseScreen.SetActive(true);
        Time.timeScale = 0.0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Resume()
    {
        isActive = false;
        pauseScreen.SetActive(false);
        Time.timeScale = 1f;
        Debug.Log("Retry Button Pressed");
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    public void Quit()
    {
        GameManager.instance.QuitGame();
        Debug.Log("Quit Button Pressed");
    }
}
