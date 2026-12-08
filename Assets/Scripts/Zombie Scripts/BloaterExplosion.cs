using UnityEngine;

public class BloaterExplosion : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float damage;
    public float interval = 1f;
    public float cooldown = 1f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        cooldown -= Time.deltaTime;
    }

    void OnTriggerStay(Collider other)
    {
        PlayerScript player = other.GetComponentInParent<PlayerScript>();

        if (player != null && cooldown <= 0)
        {
            player.TakeDamage(damage);
            cooldown = interval;
        }
    }
}
