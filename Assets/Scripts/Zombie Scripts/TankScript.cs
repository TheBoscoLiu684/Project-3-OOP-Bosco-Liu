using System.Collections;
using UnityEngine;

public class TankScript : EnemyScript
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public RagdollScript ragdoll;
    protected override void Die()
    {
        StartCoroutine(TankDeath());
        base.Die();
    }

    IEnumerator TankDeath()
    {
        zombie.isStopped = true;
        zombie.enabled = false;

        yield return new WaitForSeconds(0.5f);

        ragdoll.SetRagdoll(true);

        Destroy(gameObject, 10f);
    }

}
