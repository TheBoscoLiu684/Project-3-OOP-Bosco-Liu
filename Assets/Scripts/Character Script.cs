using UnityEngine;

public class CharacterScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float currentSpeed;
    public float health;
    public bool isDead;
    

    // Update is called once per frame
    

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
        Debug.Log(gameObject.name + " is executing CharacterScript's Die function");
        Destroy(gameObject, 10f);
    }
}
