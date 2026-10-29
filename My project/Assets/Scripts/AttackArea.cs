using NUnit.Framework;
using UnityEngine;
using Interfaces;
using System.Collections.Generic;

public class AttackArea : MonoBehaviour
{
    private List<IDamageable> _damageablesInRange;

    public List<IDamageable> Damageables => _damageablesInRange;

    public void OnTriggerEnter(Collider other)
    {
        var damageable = other.GetComponent<IDamageable>();
        if (damageable != null)
        {
            _damageablesInRange.Add(damageable);
        }
    }
    public void OnTriggerExit(Collider other)
    {
        var damageable = other.GetComponent<IDamageable>();
        if (damageable != null && _damageablesInRange.Contains(damageable))
        {
            _damageablesInRange.Remove(damageable);
        }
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
