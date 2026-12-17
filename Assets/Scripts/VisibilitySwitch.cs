using UnityEngine;

public class VisibilitySwitch : MonoBehaviour
{
    /// <summary>
    /// This script swaps one object for another to be visible when called
    /// mainly used for UI
    /// </summary>
    
    public GameObject screen;
    
    //for control visibility
    void Start()
    {
        screen.SetActive(false);
    }
    
    public void ShowScreen()
    {
        screen.SetActive(true);
    }

    //additional trigger to show screen

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            screen.SetActive(true);
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            screen.SetActive(false);
        }
    }

}
