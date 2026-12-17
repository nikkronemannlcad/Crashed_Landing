using UnityEngine;

public class WarpZone : MonoBehaviour
{
    private UIManagerCalls uiCalls;
    private bool playerInRange = false;

    private void Awake()
    {
        uiCalls = GetComponent<UIManagerCalls>();
    }

    private void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            uiCalls.LoadLevel1();
        }
        if (GameManager.instance != null)
        {
            if (GameManager.instance.allPartsCollected == true)
            {
                gameObject.SetActive(false);
            } 
        }
        
    }
    void OnTriggerEnter (Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }
}
