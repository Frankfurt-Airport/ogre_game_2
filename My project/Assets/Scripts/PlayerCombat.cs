using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Scripting.APIUpdating;

namespace OgreGame
{
    public class PlayerCombat : MonoBehaviour
    {

        private Animator animator;
        AnimatorHandler animatorHandler;
        PlayerControls inputActions;
        private bool isBigAttacking;
        private int attackCountdown = 0;
        [SerializeField] private float BigDamageAfterTime;
        [SerializeField] private int Damage;
        [SerializeField] private AttackArea _attackArea;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            animator = GetComponent<Animator>();
            animatorHandler = GetComponent<AnimatorHandler>();
        }

        public void OnAttack()
        {
            isBigAttacking = Input.GetKey(KeyCode.Mouse0);
            if (isBigAttacking && attackCountdown > 46)
            {
                animatorHandler.PlayTargetAnimation("Sword And Shield Slash",true);
                attackCountdown = 0;
            }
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
}
