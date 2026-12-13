using TMPro;
using UnityEngine;

/// <summary>World-space TMP text (inside the cupboard) that shows the keypad code.</summary>
public class CodeNote : MonoBehaviour
{
    [SerializeField] private Keypad keypad;
    [SerializeField] private TMP_Text noteText;

    private void Start()
    {
        bool ok = RefCheck.Require(keypad, this, nameof(keypad))
                & RefCheck.Require(noteText, this, nameof(noteText));
        if (ok) noteText.text = string.Join(" ", keypad.Code);
    }
}
