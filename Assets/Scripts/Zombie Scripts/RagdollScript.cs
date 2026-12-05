using UnityEngine;

public class RagdollScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Animator animator;
    public Rigidbody[] ragdollRb;
    public Collider[] ragdollCol;
    void Start()
    {
        SetRagdoll(false);
    }

    public void SetRagdoll(bool set)
    {
        animator.enabled = !set;

        foreach (Rigidbody rb in ragdollRb)
        {
            rb.isKinematic = !set;
        }
        foreach (Collider col in ragdollCol)
        {
            col.enabled = set;
        }
    }
}
