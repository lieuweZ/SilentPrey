using UnityEngine;

namespace BossFight.Camera
{
    public class CursorLocker : MonoBehaviour
    {
        private void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
        }
    }
}
