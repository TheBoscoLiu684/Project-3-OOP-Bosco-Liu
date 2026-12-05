using UnityEngine;

public class BloaterAnimationsScript : NormalZombieAnimations
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
    }

    // Update is called once per frame
    protected override void Update()
    {
        Debug.Log("Attacking: " + enemy.isAttacking +
          " | Dead: " + enemy.isDead);
        base.Update();
    }
}
