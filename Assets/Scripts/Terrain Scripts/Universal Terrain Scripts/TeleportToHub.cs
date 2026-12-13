using UnityEngine;
using UnityEngine.SceneManagement;

public class TeleportToHub : MonoBehaviour
{
    private bool playerInRange;
    

    public void Update()
    {
        if (GameManager.instance == null) return;

        if (Input.GetKeyDown(KeyCode.E) && playerInRange && GameManager.instance.allPartsCollected)
        {
            Interact();
        }
    }


    private void Interact()
    {
        GameManager.instance.LoadHubWorld();
        Debug.Log("Player has moved onto the Hub Level");

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            Debug.Log("Player Is In Hub Portal Range");
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            Debug.Log("Player Left Hub Portal Range");
        }
    }
}
