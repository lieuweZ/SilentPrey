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

    // Awake is called before everything else.
    private void Awake()
    {
        CurrentHP = _maxHP;
    }

    public void TakeDamage(int amount)
    {
        // Mathf.Clamp uses (value , min, max)
        CurrentHP = Mathf.Clamp(CurrentHP - amount, 0, 10);
        Debug.Log("GameObject gets damage:");

        if (CurrentHP <= 0)
            Die();
    }
    private void Die()
    {
        if (_isDeath) return;

        _isDeath = true;
        OnDeath?.Invoke();
        Destroy(gameObject, 0.5f);
    }
}
