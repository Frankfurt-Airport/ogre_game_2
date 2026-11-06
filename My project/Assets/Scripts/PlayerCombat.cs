using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{

    private Animator animator;
    private bool isBigAttacking;
    private int attackCountdown = 0;
    [SerializeField] private float BigDamageAfterTime;
    [SerializeField] private int Damage;
    [SerializeField] private AttackArea _attackArea;


    private IEnumerable Hit()
    {
        yield return new WaitForSeconds(BigDamageAfterTime);
        foreach(var attackAreaDamageable in _attackArea.Damageables)
        {
            attackAreaDamageable.Damage(Damage);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void OnAttack()
    {
        isBigAttacking = Input.GetKey(KeyCode.Mouse0);
        if (isBigAttacking && attackCountdown > 46)
        {
            animator.SetTrigger("BigWeaponAttack");
            attackCountdown = 0;
        }
        StartCoroutine("Hit");
    }

    // Update is called once per frame
    void Update()
    {
        // attack countdown fixes a bug where the animation was being played twice for every click.
        // animation length is 45 frames so the trigger will only be set if the animation hasn't
        // been played for 46+ frames
        attackCountdown += 1;
        OnAttack();
        
    }
}
