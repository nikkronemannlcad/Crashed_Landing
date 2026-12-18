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

    private float iFrames = 0f;
    [SerializeField] private float IframeDur = 1.25f;

    private void Start()
    {
        playerHitPoints = 3;
    }
    private void Update()
    {
        if (iFrames > 0f)
        {
            iFrames -= Time.deltaTime;
        }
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

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            TakeDamage(1);
        }
    }

    public void TakeDamage(int damage)
    {
        if (iFrames > 0f)
        {
            return;
        }

        iFrames = IframeDur;

        //Add only as stretch goal, I dont want to waste a ton of time on a push away if it dosent really change much about the gameplay as a whole,
        //I just want to give players I-frames so they dont automatically die when an enemy touches them.
        //if (attacker != null)
        //{
        //    PushAway();
        //}
        playerHitPoints -= damage;

    }

    public void PushAway()
    {
        //Stretch Goal if we can get to it we can get to it.
    }
}
