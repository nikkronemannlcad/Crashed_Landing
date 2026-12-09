using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHealthScript : MonoBehaviour
{
    public int playerHitPoints = 3;

    [SerializeField] private Image heartIcon1;
    [SerializeField] private Image heartIcon2;
    [SerializeField] private Image heartIcon3;

    [SerializeField] private Sprite HeartFull;
    [SerializeField] private Sprite HeartEmpty;

    private void Start()
    {
        playerHitPoints = 3;
    }
    private void Update()
    {
        switch (playerHitPoints)
        {
            case 0:
                heartIcon1.sprite = HeartEmpty;
                heartIcon2.sprite = HeartEmpty;
                heartIcon3.sprite = HeartEmpty;
                break;
            case 1:
                heartIcon1.sprite = HeartFull;
                heartIcon2.sprite = HeartEmpty;
                heartIcon3.sprite = HeartEmpty;
                break;
            case 2:
                heartIcon1.sprite = HeartFull;
                heartIcon2.sprite = HeartFull;
                heartIcon3.sprite = HeartEmpty;
                break;
            case 3:
                heartIcon1.sprite = HeartFull;
                heartIcon2.sprite = HeartFull;
                heartIcon3.sprite = HeartFull;
                break;

        }
    }

    //Add Iframes to this please!
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            TakeDamage(1);
        }
    }

    public void TakeDamage(int damage)
    {
        //ADD IFRAME LOGIC
        playerHitPoints -= damage;
        //made it public so enemy collision script can access it 
    }
}
