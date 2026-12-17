using UnityEngine;

public class GunScript : MonoBehaviour
{
    public GameObject Bullet;
    public AudioSource gunFire;
    public AudioSource gunReload;

    public int magSize = 5;
    public int currAmmo = 5;
    public GameObject ammoPack;


    void Start()
    {
        currAmmo = magSize;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0) && Time.timeScale != 0) {
            if (currAmmo > 0)
            {
                Instantiate(Bullet, transform.position, transform.rotation);
                currAmmo--;
                Debug.Log("Ammo: " + currAmmo);
                gunFire.pitch = Random.Range(0.7f, 1.4f);
                gunFire.Play();
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if ((other.CompareTag("Ammo")) && currAmmo < magSize)
        {
            ammoPack = other.gameObject;
            currAmmo = magSize;
            
            gunReload.Play();
            gunReload.pitch = Random.Range(0.85f, 1.15f);

            Debug.Log("ammo regened " + currAmmo);
            Destroy(ammoPack);
        }
    }

}