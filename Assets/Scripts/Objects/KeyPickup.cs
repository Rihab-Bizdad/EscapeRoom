using UnityEngine;

public class KeyPickup : MonoBehaviour, IInteractable
{
    [SerializeField] private string itemName = "SmallKey";   // "SmallKey" or "ExitKey"

    public string Prompt => $"Press E to take the {itemName}";

    private void Awake()
    {
        RefCheck.RequireText(itemName, this, nameof(itemName));
    }

    public void Interact(Interactor who)
    {
        who.Inventory.Items.Add(itemName);   // raises ItemAdded
        Destroy(gameObject);
    }
}
