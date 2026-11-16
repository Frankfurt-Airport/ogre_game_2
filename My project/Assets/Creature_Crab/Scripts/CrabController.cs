using System.Reflection;
using UnityEngine;
using UnityEngine.AI;
public class CrabController : MonoBehaviour
{
    public float fieldOfView = 15f;
    private Animator animator;
    Transform target;
    NavMeshAgent agent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        target = PlayerTracker.instance.player.transform;
        agent = GetComponent<NavMeshAgent>();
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
                animator.Play("Attack");
            }
            else if (distance <= fieldOfView)
            {
                agent.SetDestination(target.position);
                animator.Play("Run");
            }

            if (distance > fieldOfView)
            {
                animator.Play("Idle");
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
}
