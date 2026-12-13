using System;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ExitTrigger : MonoBehaviour
{
    public event Action Reached;
    private bool fired;

    private void Awake()
    {
        var col = GetComponent<Collider>();
        if (!col.isTrigger)
            Debug.LogError($"[{name}] Collider on ExitTrigger must have Is Trigger checked.", this);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (fired || !other.CompareTag("Player")) return;
        fired = true;
        Reached?.Invoke();
    }
}
