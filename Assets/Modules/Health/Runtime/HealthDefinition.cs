using GameBase.Database;
using UnityEngine;

namespace GameBase.Modules.Health
{
    [CreateAssetMenu(menuName = "GameBase/Health/Health Definition", fileName = "NewHealthDefinition")]
    public sealed class HealthDefinition : Definition
    {
        [SerializeField, Min(1f)] private float maxHealth = 100f;
        [SerializeField, Min(0f)] private float regenPerSecond;

        public float MaxHealth => maxHealth;
        public float RegenPerSecond => regenPerSecond;

        public Health Create()
        {
            return new Health(maxHealth, regenPerSecond);
        }
    }
}
