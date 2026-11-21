using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace OgreGame
{
    public class HealPlayer : MonoBehaviour
    {
        PlayerStats playerStats;
        AnimatorHandler animatorHandler;
        InputHandler inputHandler;

        [SerializeField]
        public Text countText;
        
        
        public int count;

        [SerializeField]
        public int healAmount;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            playerStats = GetComponent<PlayerStats>();
            animatorHandler = GetComponent<AnimatorHandler>();
            inputHandler = GetComponent<InputHandler>();

            count = 5;
            countText.text = count.ToString();

        }

        // Update is called once per frame
        void Update()
        {
            float delta = Time.deltaTime;
            HandleHealing(delta);
        }


        public void HandleHealing(float delta)
        {
            if (animatorHandler.anim.GetBool("IsInteracting") || count <= 0)
            {
                return;
            }
            if (inputHandler.healFlag)
            {
                animatorHandler.PlayTargetAnimation("Drinking", true);
                playerStats.Heal(healAmount);

                count -= 1;
                countText.text = count.ToString();
            }

        }
    }
}
