using System.Collections;
using UnityEngine;
using BossFight.Player;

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
            player.enabled = false;
            
            Debug.Log("Player trapped"); //temp
            
            yield return new WaitForSeconds(_stunDuration);
            
            player.enabled = true;
            
            Debug.Log("Player released"); //temp 
            Destroy(gameObject);
        }
    }
}