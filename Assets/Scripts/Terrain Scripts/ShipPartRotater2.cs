using UnityEngine;

public class ShipPartRotater2 : MonoBehaviour
{
    void Update()
    {
        transform.Rotate(Vector3.forward * Time.deltaTime * 100);
    }
}
