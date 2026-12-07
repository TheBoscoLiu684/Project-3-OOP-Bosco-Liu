using System.Collections;
using UnityEngine;
using UnityEngine.AI;


public class EnemyScript : CharacterScript
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Transform playerTarget;
    public NavMeshAgent zombie;
    public GameObject hurtbox;
    public WaveManager waveManager;

    public float attackRange;
    public float speed;
    public float lungeSpeed;
    public float lungeDistance;
    public float lungeCooldown = 4f;
    
    public bool isAttacking;
    
    protected virtual void Start()
    {
        zombie = GetComponent<NavMeshAgent>();
        playerTarget = GameObject.FindGameObjectWithTag("Player").transform;
        zombie.speed = speed;
        currentSpeed = speed;
        hurtbox.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (isDead)
            return;
        lungeCooldown -= Time.deltaTime;
        float distance = Vector3.Distance(transform.position, playerTarget.position);
        if (distance > attackRange)
        {
            zombie.isStopped = false;
            zombie.SetDestination(playerTarget.position);
        }
        else if (!isAttacking && lungeCooldown <= 0)
        {
            StartCoroutine(Lunge());
        }
    }

    protected virtual IEnumerator Lunge()
    {
        
        isAttacking = true;
        lungeCooldown = 4f;

        zombie.isStopped = false;
        zombie.speed = lungeSpeed;
        //Debug.Log("Lunging");
        Vector3 target = transform.position + transform.forward * lungeDistance;
        zombie.SetDestination(target);
        hurtbox.SetActive(true);
        yield return new WaitForSeconds(0.3f);
        hurtbox.SetActive(false);
        zombie.speed = currentSpeed;
        isAttacking = false;
    }

    protected override void Die()
    {
        zombie.isStopped = true;
        zombie.enabled = false;
        waveManager.RemoveEnemy(gameObject);
        base.Die();
    }
}
