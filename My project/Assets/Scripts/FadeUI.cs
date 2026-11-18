using OgreGame;
using UnityEngine;
using System.Collections;
using Unity.VisualScripting;

public class FadeUI : MonoBehaviour
{
    [SerializeField]
    private CanvasGroup canvasGroup;
    [SerializeField]
    private float fadeDuration = 0.5f;
    [SerializeField]
    Object player;
    PlayerStats playerStats;
    private bool animationPlaying;

    public void FadeIn()
    {
        StartCoroutine(ExecuteFadeIn());
    }
    public void FadeOut()
    {
        StartCoroutine(ExecuteFadeOut());
    }

    IEnumerator ExecuteFadeIn()
    {
        yield return new WaitForSeconds(2.3f);
        float i = 0.0f;
        while(i < 1.0f)
        {
            yield return new WaitForSeconds(0.02f);
            canvasGroup.alpha = Mathf.Lerp(i, i+0.1f, 0.1f);
            i += 0.01f;
        }
        

    }
    IEnumerator ExecuteFadeOut()
    {
        float i = 0.0f;
        while (i < 1.0f)
        {
            yield return new WaitForSeconds(0.02f);
            canvasGroup.alpha = Mathf.Lerp(1.0f-i, 1.0f-2*i, 0.1f);
            i += 0.1f;
        }
    }

    IEnumerator WaitTime(float duration)
    {
        yield return new WaitForSeconds(duration);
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
        if(playerStats.currentHealth <= 0 && !animationPlaying)
        {
            animationPlaying = true;
            FadeIn();
            WaitTime(3.0f);
            //FadeOut();

        }
    }
}
