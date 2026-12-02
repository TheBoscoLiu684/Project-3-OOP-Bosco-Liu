using UnityEngine;

public class PickUpScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int minAmmo = 1;
    public int maxAmmo = 3;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerScript player = other.GetComponent<PlayerScript>();
        if(player != null)
        {
            //give 1-3 ammo to all guns 
            foreach(GameObject guns in player.guns)
            {
                WeaponsScript weapon = guns.GetComponent<WeaponsScript>();
                int ammoAmount = Random.Range(minAmmo, maxAmmo + 1);

                weapon.resAmmo += ammoAmount;
            }
            Destroy(gameObject);
        }
    }
}
