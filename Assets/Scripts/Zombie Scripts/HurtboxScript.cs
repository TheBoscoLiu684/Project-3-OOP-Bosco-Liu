using UnityEngine;

public class HurtboxScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float damage;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerScript player = GetComponent<PlayerScript>();
        if (player != null)
        {
            player.TakeDamage(damage);
        }
    }
}
