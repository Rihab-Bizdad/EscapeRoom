using UnityEngine;

/// <summary>Used for both the cupboard and the exit door. Put it on the hinge pivot.</summary>
public class Door : MonoBehaviour, IInteractable
{
    [SerializeField] private string requiredItem = "";   // empty = never locked
    [SerializeField] private float openAngle = 90f;
    [SerializeField] private float duration = 1f;

    private InteractState state;
    private Quaternion openRotation;

    public string Prompt
    {
        get
        {
            switch (state)
            {
                case InteractState.Locked: return "Locked";
                case InteractState.Closed: return "Press E to open";
                default: return "";
            }
        }
    }

    private void Awake()
    {
        if (duration <= 0f) { Debug.LogError($"[{name}] duration must be > 0 on Door.", this); duration = 1f; }
        openRotation = transform.localRotation * Quaternion.Euler(0f, openAngle, 0f);
        state = string.IsNullOrEmpty(requiredItem) ? InteractState.Closed : InteractState.Locked;
    }

    public void Interact(Interactor who)
    {
        if (state == InteractState.Opening || state == InteractState.Open) return; // no double use

        if (state == InteractState.Locked)
        {
            if (!who.Inventory.Items.Has(requiredItem))
            {
                who.RaiseMessage($"Locked: you need the {requiredItem}");
                return;
            }
            state = InteractState.Closed;
        }

        state = InteractState.Opening;
        StartCoroutine(Animate.RotateLocal(transform, openRotation, duration,
                                           () => state = InteractState.Open));
    }
}
