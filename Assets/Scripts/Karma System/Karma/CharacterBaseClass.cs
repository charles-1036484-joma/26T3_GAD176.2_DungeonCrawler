using UnityEngine;

namespace KarmaSystem
{
    public abstract class CharacterBaseClass : MonoBehaviour
    {
        // Put what both Player and NPC should have in this base class
        [SerializeField]
        protected int maxHealth;

        [SerializeField]
        protected int health;

        public abstract void DealDamage(int amount);

        public abstract void TakeDamage(int amount);

        public abstract void Heal(int amount);
    }
}
