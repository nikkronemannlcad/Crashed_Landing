using UnityEngine;

public class WarpZoneLevel1 : MonoBehaviour
{
    private UIManagerCalls uiCalls;

    private void Awake()
    {
        uiCalls = GetComponent<UIManagerCalls>();
    }
    void OnTriggerEnter (Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            uiCalls.LoadHubWorld();
        }
    }
}
