using UnityEngine;
using TMPro;

public class AmmoTextUI : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public PlayerScript player;
    public TextMeshProUGUI ammoText;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //getting ammo from currently held gun
        WeaponsScript currentWeapon = player.guns[player.currentGun].GetComponent<WeaponsScript>();
        //display
        ammoText.text = currentWeapon.ammo + " / " + currentWeapon.resAmmo;
    }
}
