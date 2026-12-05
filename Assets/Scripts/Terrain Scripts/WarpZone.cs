using UnityEngine;

public class WarpZone : MonoBehaviour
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
            uiCalls.LoadLevel1();
        }
    }
}
