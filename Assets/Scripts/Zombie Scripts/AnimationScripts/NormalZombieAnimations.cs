using UnityEngine;
using UnityEngine.AI;

public class NormalZombieAnimations : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Animator zombieAnim;
    public EnemyScript enemy;
    public NavMeshAgent zombie;

    public bool deathTriggered;
    protected virtual void Start()
    {
        zombie = GetComponent<NavMeshAgent>();
        zombieAnim = GetComponentInChildren<Animator>();
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        if (enemy.isDead)
        {
            if (!deathTriggered)
            {
                zombieAnim.SetTrigger("Dead");
                deathTriggered = true;
            }
            return;
        }

        if (enemy.isAttacking)
        {
            zombieAnim.SetBool("isLunge", true);
            zombieAnim.SetBool("isWalk", false);

        }
        else
        {
            zombieAnim.SetBool("isLunge", false);
            zombieAnim.SetBool("isWalk", zombie.velocity.magnitude > 0.1f);
        }
    }
}
