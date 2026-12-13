using UnityEngine;

public class ItemPickup : MonoBehaviour
{   
    /// <summary>
    /// This script controls item visibility when a player collects an ship parts throughout the level
    /// This collection bool will be used by UI to trigger when that item should show up in their inventory
    /// </summary> 
    
    public GameManager gm;
    [SerializeField] private GameObject thisShipPart;

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if (gameObject.name == "ShipPartGear")
            {
                Debug.Log("got the gear");
                gm.firstShipPart = true;
            } else if (gameObject.name == "ShipPartEngine")
            {
                Debug.Log("you got the Engine Piece");
                gm.secondShipPart = true;
            }
                thisShipPart.SetActive(false);
        }
    }
}
