// Written by Henry Schmidt

using UnityEngine;

namespace OgreGame
{
    public class PlayerManager : MonoBehaviour
    {
        InputHandler inputHandler;

        public bool isInvulnerable;

        Animator anim;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            inputHandler = GetComponent<InputHandler>();
            anim = GetComponent<Animator>();
        }

        // Update is called once per frame
        void Update()
        {
            // updates animator bools
            inputHandler.IsInteracting = anim.GetBool("IsInteracting");
            inputHandler.rollFlag = false;
            inputHandler.clickTestFlag = false;
            isInvulnerable = anim.GetBool("isInvulnerable");
        }
    }
}

