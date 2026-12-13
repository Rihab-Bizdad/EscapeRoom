using UnityEngine;

public class KeypadButton : MonoBehaviour, IInteractable
{
    [SerializeField] private Keypad keypad;
    [SerializeField, Range(0, 9)] private int digit;

    public string Prompt => $"Press E: {digit}";

    private void Awake()
    {
        if (!RefCheck.Require(keypad, this, nameof(keypad))) enabled = false;
    }

    public void Interact(Interactor who)
    {
        if (keypad != null) keypad.Press(digit);
    }
}
