// Written by Henry Schmidt

using OgreGame;
using UnityEngine;
using System.Collections;
using Unity.VisualScripting;

public class FadeUI : MonoBehaviour
{
    [SerializeField]
    private CanvasGroup canvasGroup;

    [SerializeField]
    private CanvasGroup canvasGroup2;

    [SerializeField]
    Object player;
    PlayerStats playerStats;
    private bool animationPlaying;

    public void FadeIn()
    {
        StartCoroutine(ExecuteFadeIn());
    }

    IEnumerator ExecuteFadeIn()
    {
        // waits 2.3 seconds after death, then slowly presents the "game ogre" message
        yield return new WaitForSeconds(2.3f);
        float i = 0.0f;
        while(i < 1.0f)
        {
            yield return new WaitForSeconds(0.02f);
            canvasGroup.alpha = Mathf.Lerp(i, i+0.1f, 0.1f);
            i += 0.01f;
        }
        

    }

    IEnumerator Respawn()
    {
        // 10 seconds after death, presents loading screen and disables game ogre message
        yield return new WaitForSeconds(10.0f);
        canvasGroup2.alpha = 1;
        yield return new WaitForSeconds(2.5f);
        canvasGroup.alpha = 0;
        canvasGroup2.alpha = 0;
        animationPlaying = false;
    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        playerStats = player.GetComponent<PlayerStats>();
        animationPlaying = false;
        
    }

    // Update is called once per frame
    void Update()
    {
        // checks if the player is dead and the ui animations aren't already playing
        if(playerStats.currentHealth <= 0 && !animationPlaying)
        {
            animationPlaying = true;
            FadeIn();
            StartCoroutine(Respawn());

        }
    }
}
