using System;
using GameBase.Core;

namespace GameBase.Modules.Health
{
    // Pure health simulation: damage, heal, death and regeneration over time.
    // No UnityEngine dependency — fully testable in EditMode.
    public sealed class Health : ITickable
    {
        public float Max { get; }
        public float RegenPerSecond { get; }
        public float Current { get; private set; }
        public bool IsDead => Current <= 0f;

        public event Action<float> Changed;
        public event Action<float> Damaged;
        public event Action Died;

        public Health(float maxHealth, float regenPerSecond = 0f)
        {
            if (maxHealth <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(maxHealth), "Max health must be positive.");
            }
            if (regenPerSecond < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(regenPerSecond), "Regen cannot be negative.");
            }

            Max = maxHealth;
            RegenPerSecond = regenPerSecond;
            Current = maxHealth;
        }

        public void TakeDamage(float amount)
        {
            if (amount < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Damage cannot be negative.");
            }
            if (IsDead || amount == 0f)
            {
                return;
            }

            Current = Math.Max(0f, Current - amount);
            Damaged?.Invoke(amount);
            Changed?.Invoke(Current);

            if (IsDead)
            {
                Died?.Invoke();
            }
        }

        public void Heal(float amount)
        {
            if (amount < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Heal cannot be negative.");
            }
            if (IsDead || amount == 0f)
            {
                return;
            }

            SetCurrent(Current + amount);
        }

        public void Tick(float deltaTime)
        {
            if (IsDead || RegenPerSecond <= 0f)
            {
                return;
            }

            SetCurrent(Current + RegenPerSecond * deltaTime);
        }

        private void SetCurrent(float value)
        {
            var clamped = Math.Min(Max, value);
            if (clamped != Current)
            {
                Current = clamped;
                Changed?.Invoke(Current);
            }
        }
    }
}
