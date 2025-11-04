using UnityEngine;

namespace BossFight.UI
{
    public class BillboardToCamera : MonoBehaviour
    {
        [SerializeField] 
        private Camera _camera;

        private void Awake()
        {
            _camera = Camera.main;
        }

        private void LateUpdate()
        {
            Quaternion rotation = _camera.transform.rotation;
            transform.LookAt(transform.position + rotation * Vector3.forward, rotation * Vector3.up);
        }
    }
}
