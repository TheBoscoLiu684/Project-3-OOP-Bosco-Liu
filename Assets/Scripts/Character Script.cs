using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float currentSpeed;
    public float health;
    public bool isDead;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    public virtual void TakeDamage(float damage)
    {
        if(isDead) 
            return;
        health -= damage;
        if(health <= 0)
        {
            isDead = true;
            Die();
        }    
    }
    protected virtual void Die()
    {
        
        Destroy(gameObject, 10f);
    }
}
