using System.Collections;
using UnityEngine;
using BossFight.Player;

namespace BossFight.Boss.Traps
{
    public class BearTrap : MonoBehaviour
    {
        [SerializeField]
        private float _stunDuration = 3f;
        
        [SerializeField]
        private Animator _animator;
        
        private bool _isTriggered;
        
        private void OnTriggerEnter(Collider other)
        {
            if (_isTriggered) 
                return;
            
            // Check if it's the player
            PlayerMovement player = other.GetComponent<PlayerMovement>();
            if (player != null)
            {
                StartCoroutine(StunPlayer(player));
                return;
            }
            
            // Check if it's a can projectile
            CanProjectile canProjectile = other.GetComponent<CanProjectile>();
            if (canProjectile != null)
            {
                TriggerTrapWithCan(canProjectile);
            }
        }
        
        private void TriggerTrapWithCan(CanProjectile canProjectile)
        {
            _isTriggered = true;
            
            if (_animator != null)
            {
                _animator.SetTrigger("Snap");
            }
            
            Debug.Log("Bear trap triggered by can");
            
            Destroy(canProjectile.gameObject);
            
            Destroy(gameObject, _stunDuration);
        }
        
        private IEnumerator StunPlayer(PlayerMovement player)
        {
            _isTriggered = true;
            
            if (_animator != null)
            {
                _animator.SetTrigger("Snap");
            }
            
            Rigidbody rb = player.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
            
            player.enabled = false;
  
            Debug.Log("Player trapped");
            
            yield return new WaitForSeconds(_stunDuration);
            
            player.enabled = true;

            Debug.Log("Player released");
            Destroy(gameObject);
        }
    }
}