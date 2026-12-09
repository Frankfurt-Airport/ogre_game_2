// Written by Henry Schmidt

using UnityEngine;
using static UnityEngine.GraphicsBuffer;
using System.Collections;
using System.Net.NetworkInformation;

namespace OgreGame
{
    public class FogGate : MonoBehaviour
    {

        Transform playerTransform;
        [SerializeField]
        CanvasGroup canvasGroup1;
        [SerializeField]
        float maxDistanceAway;
        public bool activated;

        [SerializeField]
        CanvasGroup canvasGroup2;

        [SerializeField]
        ParticleSystem part;

        BoxCollider clider;

        bool coroutineRunning;

        bool otherCoroutineRunning;

        [SerializeField]
        PlayerStats playerStats;


        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            playerTransform = PlayerTracker.instance.player.transform;
            activated = false;
            part = GetComponentInChildren<ParticleSystem>();
            clider = GetComponent<BoxCollider>();
            coroutineRunning = false;
            otherCoroutineRunning = false;
        }

        // Update is called once per frame
        void Update()
        {
            // checks to see if the distance from the player to the fog gate is below a specified threshold and that the gate has not been activated
            float distance = Vector3.Distance(playerTransform.position, transform.position);
            if (distance <= maxDistanceAway && !activated)
            {
                canvasGroup1.alpha = 1;
                bool pressedE = Input.GetKey(KeyCode.E);
                if (pressedE)
                {
                    // if player is in range and presses e, activates boss and stops particles
                    activated = true;
                    part.Stop();
                    
                    if (!coroutineRunning)
                    {
                        StartCoroutine(BossActive2());
                    }
                }
            }
            else
            {
                // hide ui if not in range
                canvasGroup1.alpha = 0;
            }
            if (playerStats.currentHealth <= 0 & !otherCoroutineRunning)
            {
                // resets the boss after player dies
                StartCoroutine(BossInactive());
            }
        }

        IEnumerator BossActive2()
        {
            // disables fog gate collision, shows boss health bar
            coroutineRunning = true;
            yield return new WaitForSeconds(5.0f);
            clider.enabled = false;
            canvasGroup2.alpha = 1;
            otherCoroutineRunning = false;

        }

        IEnumerator BossInactive()
        {
            // enables fog gate collision, hides boss health bar, enables particles
            coroutineRunning = false;
            otherCoroutineRunning = true;
            yield return new WaitForSeconds(10.0f);
            canvasGroup2.alpha = 0;
            part.Play();
            clider.enabled = true;
            activated = false;
        }
        void OnDrawGizmosSelected()
        {
            // for editing. draws a red wire sphere with radius maxDistanceAway from the fog gate
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, maxDistanceAway);
        }
    }
}
