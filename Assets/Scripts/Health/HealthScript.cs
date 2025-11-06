using UnityEngine;
using UnityEngine.Events;

public class HealthScript : MonoBehaviour
{
    // add player obj to this script
    [SerializeField]
    private GameObject _player;
    [SerializeField]
    private GameObject _bossPrefab;

    [SerializeField]
    private int _maxHP;
    public int MaxHP { get; private set; }
    public int CurrentHP { get; private set; }

    private bool _isDeath;

    public UnityEvent OnDeath;
    public UnityEvent OnDamage;
}
