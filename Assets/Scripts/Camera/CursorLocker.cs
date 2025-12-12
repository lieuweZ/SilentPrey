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
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }
    }
}
