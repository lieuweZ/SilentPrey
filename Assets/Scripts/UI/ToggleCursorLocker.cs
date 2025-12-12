using BossFight.Camera;
using BossFight.Managers;
using UnityEngine;

public class ToggleCursorLocker : MonoBehaviour
{

    [Header("Get CursorLocker Script")]
    private CursorLocker _CursorLocker;

    private UIManager _UIManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _CursorLocker = GetComponent<CursorLocker>();
    }

    private void SwitchCaseCursorLocker()
    {

    }
}
