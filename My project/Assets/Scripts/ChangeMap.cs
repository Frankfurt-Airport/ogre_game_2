// Written by Melanie Veith

using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeMap : MonoBehaviour
{

    [SerializeField]
    public string targetScene;

    private void OnTriggerEnter(Collider other)
    {
        // if the player enters the door's box collider trigger, they'll get sent to the next map
        if(other.tag == "Player")
        {
            SceneManager.LoadScene(targetScene);
        }
    }
}
