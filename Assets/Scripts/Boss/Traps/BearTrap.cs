using System.Collections;
using UnityEngine;
using BossFight.Player;
using DG.Tweening;

namespace BossFight.Boss.Traps
{
    public class BearTrap : MonoBehaviour
    {
        [SerializeField]
        private float _stunDuration = 3f;
        
        private bool _isTriggered;
        
        private void OnTriggerEnter(Collider other)
        {
            if (_isTriggered) 
                return;
            
            PlayerMovement player = other.GetComponent<PlayerMovement>();
            if (player != null)
            {
                StartCoroutine(StunPlayer(player));
            }
        }
        
        private IEnumerator StunPlayer(PlayerMovement player)
        {
            _isTriggered = true;
            
            Transform mesh = transform.GetChild(0);
            mesh.DOLocalRotate(new Vector3(0f, 0f, 0f), 0.1f);
            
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