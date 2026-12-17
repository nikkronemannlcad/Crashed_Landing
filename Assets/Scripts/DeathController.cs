using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathController : MonoBehaviour
{
    /// <summary>
    /// This script will be on the player and control when they die!
    /// </summary>
    public PlayerHealthScript phs;
    [SerializeField] private GameObject loseScreen;
    private GameObject player;
    private GameObject playerCamera;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        playerCamera = GameObject.FindGameObjectWithTag("MainCamera");
    }

    void Update()
    {
        if (phs.playerHitPoints <= 0) //when you lose
        {
            GameManager.instance.firstShipPart = false;
            GameManager.instance.secondShipPart = false;
            Debug.Log("playerlost");
            loseScreen.SetActive(true);
            Time.timeScale = 0.0f;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true; 
        }
    }

    public void Retry()
    {
        GameManager.instance.ReloadCurrentScene();
        Destroy(player);
        Debug.Log("Retry Button Pressed");
    }
    public void Quit()
    {
        GameManager.instance.QuitGame();
        Debug.Log("Quit Button Pressed");
    }
}
