using System;
using UnityEngine;

namespace GameBase.Modules.Health
{
    // View only: scales the fill transform on the X axis to Current/Max.
    public sealed class HealthBarView : MonoBehaviour
    {
        [SerializeField] private HealthComponent source;
        [SerializeField] private Transform fill;

        private void Awake()
        {
            if (source == null || fill == null)
            {
                throw new InvalidOperationException(
                    $"HealthBarView on '{name}' needs both a HealthComponent source and a fill Transform assigned in the Inspector.");
            }
        }

        private void OnEnable()
        {
            source.Health.Changed += OnHealthChanged;
            OnHealthChanged(source.Health.Current);
        }

        private void OnDisable()
        {
            source.Health.Changed -= OnHealthChanged;
        }

        private void OnHealthChanged(float current)
        {
            var scale = fill.localScale;
            scale.x = current / source.Health.Max;
            fill.localScale = scale;
        }
    }
}
