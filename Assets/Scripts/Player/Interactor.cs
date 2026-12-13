using System;
using UnityEngine;

public class Interactor : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private float range = 2.5f;
    [SerializeField] private KeyCode interactKey = KeyCode.E;

    public PlayerInventory Inventory => inventory;

    public event Action<string> PromptChanged;   // empty string = hide prompt
    public event Action<string> MessageRaised;   // "Locked", "Wrong code"...

    private IInteractable current;
    private string lastPrompt = "";

    private void Awake()
    {
        bool ok = RefCheck.Require(playerCamera, this, nameof(playerCamera))
                & RefCheck.Require(inventory, this, nameof(inventory));
        if (!ok) enabled = false;
    }

    private void Update()
    {
        current = null;
        var ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, range, ~0, QueryTriggerInteraction.Ignore))
            current = hit.collider.GetComponentInParent<IInteractable>();

        string prompt = current != null ? current.Prompt : "";
        if (prompt != lastPrompt)
        {
            lastPrompt = prompt;
            PromptChanged?.Invoke(prompt);
        }

        if (current != null && Input.GetKeyDown(interactKey))
            current.Interact(this);
    }

    public void RaiseMessage(string message) => MessageRaised?.Invoke(message);
}
