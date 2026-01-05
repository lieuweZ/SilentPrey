using UnityEngine;

namespace BossFight.Player
{
    public class CanInventory : MonoBehaviour
    {
        private int _canCount = 0;

        public int CanCount => _canCount;

        public void AddCan()
        {
            _canCount++;
            Debug.Log($"Can added. Total: {_canCount}");
        }

        public void RemoveCan()
        {
            if (_canCount > 0)
            {
                _canCount--;
                Debug.Log($"Can thrown. Remaining: {_canCount}");
            }
        }
    }
}
        