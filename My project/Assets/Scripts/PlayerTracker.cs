// written by Melanie Veith
// code from https://www.youtube.com/watch?v=xppompv1DBg

using UnityEngine;

public class PlayerTracker : MonoBehaviour
{
    #region Singleton
    
    public static PlayerTracker instance;

    void Awake()
    {
        instance = this;
    }

    #endregion
    public GameObject player;
} 

