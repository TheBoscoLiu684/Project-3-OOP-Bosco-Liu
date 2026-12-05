using UnityEngine;

public class BloaterScript : EnemyScript
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject bloaterBoom;
    protected override void Start()
    {
        bloaterBoom.SetActive(false);
        base.Start();
    }

    protected override void Die()
    {
        BloaterExplode();
        base.Die();
    }

    public void BloaterExplode()
    {
        bloaterBoom.SetActive(true);
    }
}
