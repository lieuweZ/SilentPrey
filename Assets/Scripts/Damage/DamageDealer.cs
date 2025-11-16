using BossFight.Health;
using UnityEngine;

public class DamageDealer : MonoBehaviour
{
    private HealthScript _health;
    public int damage;

    public void DoDamage(GameObject _targetGameObject, LayerMask layer, int amount)
    {
        if (_targetGameObject == null) return;
        
        _health = _targetGameObject.GetComponent<HealthScript>();
        if (_health != null)
            _health.TakeDamage(amount);
    }
}
