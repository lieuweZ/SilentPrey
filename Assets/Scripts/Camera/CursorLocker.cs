using BossFight.Managers;
using UnityEngine;

namespace BossFight.Camera
{
    public class CursorLocker : MonoBehaviour
    {
        public void SetCursorSwitch(bool UIActive)
        {
            if (UIActive)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                Debug.Log("Cursor is Unlocked, because UI is Active");
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                Debug.Log("Cursor is locked");
            }
        }
    }
}
