using Interfaces;
using UnityEngine;

public class SimpleEnemy : MonoBehaviour, IDamageable
{

    public void Damage(int damageAmount)
    {
        Debug.Log($"ouch! {damageAmount}");
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
