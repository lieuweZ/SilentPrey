using BossFight.InputParser;
using UnityEngine;

namespace BossFight.Player.Combat
{
    [RequireComponent(typeof(PlayerInputParser))]
    public class PlayerAttack : MonoBehaviour
    {
        [SerializeField]
        private Transform _weaponHolder;
        
        [SerializeField]
        private GameObject _weaponPrefab;

        private PlayerInputParser _input;
        private MeleeWeapon _currentWeapon;

        private void Awake()
        {
            _input = GetComponent<PlayerInputParser>();
        }
        
        private void OnEnable()
        {
            _input.OnAttack += HandleAttack;
        }

        private void OnDisable()
        {
            _input.OnAttack -= HandleAttack;
        }
        
        private void HandleAttack()
        {
            if (_currentWeapon != null)
                _currentWeapon.Attack();
        }

        public void EquipWeapon(GameObject weaponPrefab)
        {
            if (_currentWeapon != null)
                Destroy(_currentWeapon.gameObject);

            GameObject weaponObject = Instantiate(weaponPrefab, _weaponHolder);
            _currentWeapon = weaponObject.GetComponent<MeleeWeapon>();
        }
        public bool HasWeapon => _currentWeapon  != null;
    }
}