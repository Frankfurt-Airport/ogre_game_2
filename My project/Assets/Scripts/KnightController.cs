// written by Melanie Veith
// some code from https://www.youtube.com/watch?v=xppompv1DBg

using System.Security;
using UnityEngine;

// very similar to goblin controller since enemies attack the same way
public class KnightController : MonoBehaviour
{
    public float fieldOfView = 10f;
    private Animator animator;
    Transform target;
    UnityEngine.AI.NavMeshAgent agent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        target = PlayerTracker.instance.player.transform;
        agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // knight will follow player ("target")
        float distance = Vector3.Distance(target.position, transform.position);
        // animator part I
        if (!animator.GetBool("IsDead"))
        {
            if (distance < 2)
            {
                animator.Play("attack");
            }
            else if (distance <= fieldOfView)
            {
                agent.SetDestination(target.position);
                animator.Play("runfast");
            }

            if (distance > fieldOfView)
            {
                animator.Play("idlelace");
            }
        }
    }
    // this chunk of code is to draw the enemy's field of view in the editor
    // so i can see where it is       
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, fieldOfView);
    }
    // animator part II
    public void EnableIsAttacking()
    {
        animator.SetBool("IsAttacking", true);
    }
    public void DisableIsAttacking()
    {
        animator.SetBool("IsAttacking", false);
    }
}

