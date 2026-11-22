using System.Security;
using UnityEngine;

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

    // Update is called once per frame
    void Update()
    {
        float distance = Vector3.Distance(target.position, transform.position);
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

    public void EnableIsAttacking()
    {
        animator.SetBool("IsAttacking", true);
    }
    public void DisableIsAttacking()
    {
        animator.SetBool("IsAttacking", false);
    }
}

