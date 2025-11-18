using BossFight.HealthMap;
using UnityEngine;

namespace BossFight.Damage
{
    public static class DamageDealer
    {
        public static void DoDamage(GameObject targetGameObject, int amount)
        {
            if (targetGameObject == null) return;

            var health = targetGameObject.GetComponent<Health>();
            if (health != null)
                health.TakeDamage(amount);
        }
    }
}
