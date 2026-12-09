// this script came with the health bar asset from the Unity Asset Store
// commented by Melanie Veith

// parent class for hitbox
// get and set health

using UnityEngine;

namespace Ilumisoft.HealthSystem
{
    /// <summary>
    /// Abstract base class for the hitbox component
    /// </summary>
    public abstract class HitboxComponent : MonoBehaviour
    {
        public abstract HealthComponent Health { get; protected set; }

        public abstract void ApplyDamage(float damageAmount);
    }
}