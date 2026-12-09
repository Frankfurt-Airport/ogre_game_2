// written by Melanie Veith
// some code from https://www.youtube.com/watch?v=xppompv1DBg

using System.Reflection;
using UnityEngine;
using UnityEngine.AI;
public class GoblinController : MonoBehaviour
{
    // field of view for when the goblin can see player
    public float fieldOfView = 10f;
    private Animator animator;
    Transform target;
    NavMeshAgent agent;
    // on start track player using navmesh
    void Start()
    {
        target = PlayerTracker.instance.player.transform;
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        // moves the goblin towards the player
        float distance = Vector3.Distance(target.position, transform.position);
        // animations for goblin part I
        if (!animator.GetBool("IsDead"))
        {
            if (distance < 2)
            {
                animator.Play("Attack1");
            }
            else if (distance <= fieldOfView)
            {
                agent.SetDestination(target.position);
                animator.Play("run");
            }

            if (distance > fieldOfView)
            {
                animator.Play("Idle2");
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
    // animations for goblin part II
    public void EnableIsAttacking()
    {
        animator.SetBool("IsAttacking", true);
    }
    public void DisableIsAttacking()
    {
        animator.SetBool("IsAttacking", false);
    }
}
