using UnityEngine;

public class ShipPartRotater : MonoBehaviour
{
    void Update()
    {
        transform.Rotate(Vector3.up * Time.deltaTime * 100);
    }
}
