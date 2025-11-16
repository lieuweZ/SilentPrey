using BossFight.Health;
using UnityEngine;
using UnityEngine.Events;

public class DamageDealer : MonoBehaviour
{
    [SerializeField]
    private HealthScript healthScript;
    public int damage;

    public void OnCollisionEnter(Collision collision)
    {
        
    }
}
