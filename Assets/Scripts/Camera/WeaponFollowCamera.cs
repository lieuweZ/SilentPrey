using UnityEngine;

namespace BossFight.Camera
{
    public class WeaponFollowCamera : MonoBehaviour
    {
        [SerializeField]
        private Transform _camera;
        
        private Vector3 _offset;
        
        private void Start()
        {
            if (_camera != null)
            {
                _offset = transform.position - _camera.position;
            }
        }
        
        private void LateUpdate()
        {
            if (_camera != null)
            {
                transform.position = _camera.position + _camera.rotation * _offset;
                transform.rotation = _camera.rotation;
            }
        }
    }
}