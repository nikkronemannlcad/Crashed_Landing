using UnityEngine;

public class ShipDeposit : MonoBehaviour
{
    /// <summary>
    /// This script manages when a player can deposit ship parts and alters their inventory when it does
    /// It also adds a visual indicator on the ship that it is fixed
    /// It uses the collection bool from the last item pickup to trigger this
    /// </summary>
     
    
    private bool inShipZone;

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Debug.Log("canDeposit");
            inShipZone = true;
        } 
    }

    void OnTriggerExit(Collider other)
    {
        inShipZone = false;
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && GameManager.instance.allPartsCollected == true && inShipZone)
        {
            Debug.Log("dropped off the items");
            GameManager.instance.LoadEndScreen();
        }
    }
}
