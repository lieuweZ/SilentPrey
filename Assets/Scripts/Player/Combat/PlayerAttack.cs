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
        
        [SerializeField]
        private GameObject _startingWeaponPrefab; // temp

        private PlayerInputParser _input;
        private MeleeWeapon _currentWeapon;

        private void Awake()
        {
            _input = GetComponent<PlayerInputParser>();
            
            // Temp spawn met knife voor testen
            if (_startingWeaponPrefab != null)
            {
                Debug.Log("Spawning starting weapon");
                EquipWeapon(_startingWeaponPrefab);
            }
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