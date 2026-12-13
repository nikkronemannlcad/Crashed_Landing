using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    /// <summary>
    /// WILL PROBABLY BE AMENDED INTO A GAME MANAGER!!
    /// For now, the UI manager is for displaying if a ship part has been collected and checks against the item pickup script to display the correct UI image
    /// </summary>
     
    public GameManager gm;
    public GunScript gs;
    [SerializeField] private Image sp1Inventory;
    [SerializeField] private Image sp2Inventory;

    [SerializeField] private Sprite gear;
    [SerializeField] private Sprite enginePiece;

    [SerializeField] private Image ammoBar1;
    [SerializeField] private Image ammoBar2;
    [SerializeField] private Image ammoBar3;
    [SerializeField] private Image ammoBar4;
    [SerializeField] private Image ammoBar5;

    [SerializeField] private Sprite ammoBarFull;
    [SerializeField] private Sprite ammoBarEmpty;

    private int ammocount;

    private void Start()
    {
        if (gs == null)
        {
            gs = FindFirstObjectByType<GunScript>();
        }
        if (gm == null)
        {
            gm = FindFirstObjectByType<GameManager>();
        }
    }

    void Update()
    {
        if (gs == null)
        {
            gs = FindFirstObjectByType<GunScript>();
            return;
        }
        if (gm == null)
        {
            gm = FindFirstObjectByType<GameManager>();
        }
        ammocount = gs.currAmmo;

        if (gm != null)
        {
            if (gm.firstShipPart == false && gm.secondShipPart == false)
            {
                sp1Inventory.enabled = false;
                sp2Inventory.enabled = false;
            }
            if (gm.firstShipPart == true && gm.secondShipPart == false)
            {
                sp1Inventory.enabled = true;
                sp1Inventory.sprite = gear;

                sp2Inventory.enabled = false;
                sp2Inventory.sprite = null;
            } else if (gm.firstShipPart == false && gm.secondShipPart == true)
            {
                sp1Inventory.enabled = true;
                sp1Inventory.sprite = enginePiece;

                sp2Inventory.enabled = false;
                sp2Inventory.sprite = null;
            } else if (gm.firstShipPart == true && gm.secondShipPart == true)
            {
                sp1Inventory.enabled = true;
                sp1Inventory.sprite = gear;

                sp2Inventory.enabled = true;
                sp2Inventory.sprite = enginePiece;
            } else
            {
                sp1Inventory.enabled = false;
                sp2Inventory.enabled = false;
            }
        }
        switch (ammocount)
        {
            case 0:
                ammoBar1.sprite = ammoBarEmpty;
                ammoBar2.sprite = ammoBarEmpty;
                ammoBar3.sprite = ammoBarEmpty;
                ammoBar4.sprite = ammoBarEmpty;
                ammoBar5.sprite = ammoBarEmpty;
                break;

            case 1:
                ammoBar1.sprite = ammoBarFull;
                ammoBar2.sprite = ammoBarEmpty;
                ammoBar3.sprite = ammoBarEmpty;
                ammoBar4.sprite = ammoBarEmpty;
                ammoBar5.sprite = ammoBarEmpty;
                break;

            case 2:
                ammoBar1.sprite = ammoBarFull;
                ammoBar2.sprite = ammoBarFull;
                ammoBar3.sprite = ammoBarEmpty;
                ammoBar4.sprite = ammoBarEmpty;
                ammoBar5.sprite = ammoBarEmpty;
                break;

            case 3:
                ammoBar1.sprite = ammoBarFull;
                ammoBar2.sprite = ammoBarFull;
                ammoBar3.sprite = ammoBarFull;
                ammoBar4.sprite = ammoBarEmpty;
                ammoBar5.sprite = ammoBarEmpty;
                break;

            case 4:
                ammoBar1.sprite = ammoBarFull;
                ammoBar2.sprite = ammoBarFull;
                ammoBar3.sprite = ammoBarFull;
                ammoBar4.sprite = ammoBarFull;
                ammoBar5.sprite = ammoBarEmpty;
                break;

            case 5:
                ammoBar1.sprite = ammoBarFull;
                ammoBar2.sprite = ammoBarFull;
                ammoBar3.sprite = ammoBarFull;
                ammoBar4.sprite = ammoBarFull;
                ammoBar5.sprite = ammoBarFull;
                break;

        }

        //this if statement will be duped per item collected 
        //however! i want to talk to everyone more about this but the items would each have a specific UI sprite so it makes sense to attach them to a specific variable each
        //but if we collect all of the items in order then use them, we can probably switch it to an integer that is added to per item collect as we go throuhg the levels chronologically!
        //for now the display is attached to a bool we will probably edit this though!
    }
}
