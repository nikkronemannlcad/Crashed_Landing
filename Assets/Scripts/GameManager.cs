using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{   
    /// <summary>
    /// This script is for managing which scenes will be loaded depending on what the player does.
    /// Each level needs a way to return to the hub world, which will then need to lead to the next level
    /// </summary>
    
    public List <string> sceneNames;
    public Image blackScreenImage;

    //public ship parts collected manager
    public bool allPartsCollected = false;
    public bool firstShipPart = false;
    public bool secondShipPart = false;

    public static GameManager instance;
    void Awake()
    {

        if (instance == null)
        {
            instance = this;
            allPartsCollected = false;
            firstShipPart = false;
            secondShipPart = false;
            Time.timeScale = 1f;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (firstShipPart == true && secondShipPart == true)
        {
            allPartsCollected = true;
        }
    }

    //seperating each level into its own function to call for now...may keep depending on long run use
    //it'll just be easier to have a way to call the functions directly once we hammer out when the player moves on
    public void LoadMenu()
    {
       Time.timeScale = 1;
       StartCoroutine(SceneLoadTimer(sceneNames[0]));

        //resets all progress
        allPartsCollected = false;
        firstShipPart = false;
        secondShipPart = false;
    }

    public void LoadHubWorld()
    {
       Time.timeScale = 1;
        Debug.Log("hub loaded");
        StartCoroutine(SceneLoadTimer(sceneNames[1]));
    }

    public void LoadLevel1()
    {
       Time.timeScale = 1;
       StartCoroutine(SceneLoadTimer(sceneNames[2]));
    }

    public void LoadEndScreen()
    {
       Time.timeScale = 1;
        StartCoroutine(SceneLoadTimer(sceneNames[3]));

        //resets all progress
        allPartsCollected = false;
        firstShipPart = false;
        secondShipPart = false;
    }

    public void ReloadCurrentScene()
    {
        Time.timeScale = 1;
        StartCoroutine(SceneLoadTimer(SceneManager.GetActiveScene().name));
    }
    public void QuitGame()
    {
        Application.Quit();
    }

    IEnumerator SceneLoadTimer(string scene)
    {
        float timer = 0f;
        float duration = 1f;

        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;
            float lerp = timer / duration;

            blackScreenImage.color = Color.Lerp(Color.clear, Color.black, lerp);

            yield return null;
        }

        yield return new WaitForSecondsRealtime(0.8f);

        SceneManager.LoadScene(scene);

        yield return null;

        timer = 0f;
        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;
            blackScreenImage.color = Color.Lerp(Color.black, Color.clear, timer / duration);
            yield return null;
        }
        blackScreenImage.color = Color.clear;
    }
}
