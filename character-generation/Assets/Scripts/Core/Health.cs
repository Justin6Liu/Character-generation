using UnityEngine;

namespace CharacterGeneration.Core
{
    public class Health : MonoBehaviour, IHealthPool
    {
        [SerializeField] private int maxHealth = 100;
        [SerializeField] private int currentHealth = 100;

        public int CurrentHealth => currentHealth;
        public int MaxHealth => maxHealth;

        private void Awake()
        {
            currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        }

        private void OnValidate()
        {
            maxHealth = Mathf.Max(1, maxHealth);
            currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        }

        public void TakeDamage(int amount)
        {
            if (amount <= 0 || IsDead())
            {
                return;
            }

            currentHealth = Mathf.Max(0, currentHealth - amount);
        }

        public void Heal(int amount)
        {
            if (amount <= 0 || IsDead())
            {
                return;
            }

            currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        }

        public bool IsDead()
        {
            return currentHealth <= 0;
        }
    }
}
